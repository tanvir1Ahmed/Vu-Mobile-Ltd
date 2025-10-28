# React Challenge Starter

This is a minimal React + TypeScript project scaffolded with Vite.

## Scripts

- `npm run dev` — Start the dev server (default: http://localhost:5173)
- `npm run build` — Type-check and build for production
- `npm run preview` — Preview the production build locally
- `npm run lint` — Lint the codebase
- `npm run format` — Format with Prettier

## Getting started (Windows PowerShell)

```powershell
# Install dependencies
npm install

# Start the dev server
npm run dev
```

Then open your browser to http://localhost:5173.

## Notes
- TypeScript strict mode is enabled.
- ESLint and Prettier are configured and can be adjusted in `.eslintrc.cjs` and `.prettierrc`.
- App entry is in `src/main.tsx`, and the root component is `src/App.tsx`.

## Configure API endpoint

This project posts to an ASP.NET API endpoint visible in your screenshot (`[HttpPost("Create")]`).

Set the base URL via environment variable so the app can reach your backend:

1. Copy `.env.example` to `.env.local` and adjust:

	```env
	VITE_API_BASE_URL=https://localhost:44309/api/users
	```

	The form will POST to `$VITE_API_BASE_URL/create`.

2. Restart the dev server after changing env files.

### Local dev without CORS (recommended)

The Vite dev server proxies `/api/*` to your ASP.NET backend on `https://localhost:44309`.

- In dev, calls go to `/api/users/create` and are forwarded to `https://localhost:44309/api/users/create`.
- This avoids CORS during development and ignores self-signed cert issues.

If you prefer calling the backend directly from the browser (no proxy), make sure CORS is enabled on the API.

### Enabling CORS in ASP.NET (if not using the proxy)

Minimal hosting (.NET 6+), in `Program.cs`:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
	options.AddPolicy("DevCors", policy =>
		policy.WithOrigins("http://localhost:5173")
			  .AllowAnyHeader()
			  .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("DevCors");

app.MapControllers();

app.Run();
```

Classic Startup style:

```csharp
public void ConfigureServices(IServiceCollection services)
{
	services.AddCors(options =>
	{
		options.AddPolicy("DevCors", builder =>
			builder.WithOrigins("http://localhost:5173")
				   .AllowAnyHeader()
				   .AllowAnyMethod());
	});
}

public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
{
	app.UseCors("DevCors");
	app.UseRouting();
	app.UseEndpoints(endpoints => endpoints.MapControllers());
}
```
