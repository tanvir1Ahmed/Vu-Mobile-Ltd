using System.Data;
using Coding_Chalange__1.Repository;
using Coding_Chalange__1.Repository.UserRepository;
using Coding_Chalange__1.Services.UserService;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);

// Ensure the database and tables exist (leveraging existing EF Core context)
_ = new AppDbContext();

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register IDbConnection for Dapper using the configured connection string
builder.Services.AddScoped<IDbConnection>(_ =>
    new SqliteConnection(builder.Configuration.GetConnectionString("Default")));

// Register application services
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddMemoryCache();

// CORS: allow the Vite dev server and common localhost origins in development
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173",
                "https://localhost:5173",
                "http://localhost:5177",
                "https://localhost:5177",
                "http://127.0.0.1:5173",
                "https://127.0.0.1:5173",
                "http://127.0.0.1:5177",
                "https://127.0.0.1:5177"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Avoid HTTPS redirection in development to simplify local setup and proxying
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("DevCors");

app.UseAuthorization();

app.MapControllers();

app.Run();
