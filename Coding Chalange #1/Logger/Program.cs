using Serilog;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;

if (!OperatingSystem.IsWindows())
{
	Console.WriteLine("System health monitor requires Windows.");
	return;
}

Log.Logger = new LoggerConfiguration()
	.MinimumLevel.Information()
	.WriteTo.File(
		path: "logs/system-metrics-.log",
		rollingInterval: RollingInterval.Day,
		retainedFileCountLimit: 10,
		buffered: false)
	.CreateLogger();

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, args) =>
{
	args.Cancel = true;
	cts.Cancel();
};

Console.WriteLine("System health monitor running. Press Ctrl+C to exit.");
Log.Information("System health monitor started. Press Ctrl+C to exit.");

try
{
	var sampler = new SystemMetricsSampler();
	await MonitorAsync(sampler, cts.Token);
}
catch (OperationCanceledException)
{
	Log.Information("System health monitor stopping after cancellation.");
}
catch (Exception ex)
{
	Log.Fatal(ex, "Unexpected failure while monitoring system metrics.");
}
finally
{
	Console.WriteLine("System health monitor stopped.");
	Log.CloseAndFlush();
}

static async Task MonitorAsync(SystemMetricsSampler sampler, CancellationToken cancellationToken)
{
	using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));
	var sampleIndex = 0;

	while (await timer.WaitForNextTickAsync(cancellationToken))
	{
		sampleIndex++;
		var metrics = sampler.Sample();

		Log.Information(
			"Sample {SampleIndex} at {Timestamp:o} | CPU {CpuUsagePercent:F2}% | Memory Used {MemoryUsedGb:F2} GB ({MemoryUsedPercent:F2}%)",
			sampleIndex,
			metrics.TimestampUtc,
			metrics.CpuUsagePercent,
			metrics.MemoryUsedGb,
			metrics.MemoryUsedPercent);
	}
}

// Uses Win32 APIs to capture system-wide CPU and memory statistics.
[SupportedOSPlatform("windows")]
sealed class SystemMetricsSampler
{
	private ProcessorTimes _previous;
	private bool _hasBaseline;

	public SystemMetricsSampler()
	{
		_previous = ReadProcessorTimes();
		_hasBaseline = true;
	}

	public SystemMetrics Sample()
	{
		if (!_hasBaseline)
		{
			throw new InvalidOperationException("CPU sampler has not been initialised.");
		}

		var current = ReadProcessorTimes();

		var idleDelta = current.Idle - _previous.Idle;
		var kernelDelta = current.Kernel - _previous.Kernel;
		var userDelta = current.User - _previous.User;

		_previous = current;

		var totalDelta = kernelDelta + userDelta;
		var busyDelta = totalDelta > idleDelta ? totalDelta - idleDelta : 0UL;

		var cpuUsagePercent = totalDelta > 0
			? busyDelta / (double)totalDelta * 100.0
			: 0.0;

		var memoryStatus = GetMemoryStatus();
		var usedBytes = memoryStatus.TotalPhysicalBytes > memoryStatus.AvailablePhysicalBytes
			? memoryStatus.TotalPhysicalBytes - memoryStatus.AvailablePhysicalBytes
			: 0UL;

		var usedPercent = memoryStatus.TotalPhysicalBytes > 0
			? usedBytes / (double)memoryStatus.TotalPhysicalBytes * 100.0
			: 0.0;

		var usedGb = usedBytes / (1024.0 * 1024 * 1024);

		return new SystemMetrics(DateTimeOffset.UtcNow, cpuUsagePercent, usedGb, usedPercent);
	}

	private static ProcessorTimes ReadProcessorTimes()
	{
		if (!GetSystemTimes(out var idle, out var kernel, out var user))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error(), "Unable to read system processor times.");
		}

		return new ProcessorTimes(ToUInt64(idle), ToUInt64(kernel), ToUInt64(user));
	}

	private static MemoryStatusSnapshot GetMemoryStatus()
	{
		var status = new MEMORYSTATUSEX();
		status.dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>();

		if (!GlobalMemoryStatusEx(ref status))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error(), "Unable to read global memory status.");
		}

		return new MemoryStatusSnapshot(status.ullTotalPhys, status.ullAvailPhys);
	}

	private static ulong ToUInt64(FILETIME time)
	{
		return ((ulong)time.dwHighDateTime << 32) | time.dwLowDateTime;
	}

	private readonly record struct ProcessorTimes(ulong Idle, ulong Kernel, ulong User);
	private readonly record struct MemoryStatusSnapshot(ulong TotalPhysicalBytes, ulong AvailablePhysicalBytes);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetSystemTimes(out FILETIME idleTime, out FILETIME kernelTime, out FILETIME userTime);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

	[StructLayout(LayoutKind.Sequential)]
	private struct FILETIME
	{
		public uint dwLowDateTime;
		public uint dwHighDateTime;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	private struct MEMORYSTATUSEX
	{
		public uint dwLength;
		public uint dwMemoryLoad;
		public ulong ullTotalPhys;
		public ulong ullAvailPhys;
		public ulong ullTotalPageFile;
		public ulong ullAvailPageFile;
		public ulong ullTotalVirtual;
		public ulong ullAvailVirtual;
		public ulong ullAvailExtendedVirtual;
	}
}

internal readonly record struct SystemMetrics(
	DateTimeOffset TimestampUtc,
	double CpuUsagePercent,
	double MemoryUsedGb,
	double MemoryUsedPercent);
