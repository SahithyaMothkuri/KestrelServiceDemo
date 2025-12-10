using AeroChat;
using HID.Aero.ScpdNet.Wrapper;
using KestrelServiceDemo.Data;
using KestrelServiceDemo.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSingleton<IGui, ConsoleGui>();
builder.Services.AddSingleton<ScpdWrite>();
builder.Services.AddSingleton<ScpdRead>();
builder.Services.AddSingleton<AeroHost>();
builder.Services.AddSingleton<ScpListenerState>();
builder.Services.AddSingleton<ChannelPortRegistry>();
builder.Services.AddSingleton<TransactionExpectationService>();
builder.Services.AddSingleton<Controller>();
builder.Services.AddHostedService<ScpListenerService>();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "HID Aero Service API",
        Version = "v1",
        Description = "ASP.NET Core Web API running on Kestrel with SQL Server"
    });
});

// Connect to SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.CommandTimeout(120)  // 120 seconds
    );
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configure Kestrel
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5000); // HTTP
    options.ListenAnyIP(5001, listenOptions => listenOptions.UseHttps()); // HTTPS
});

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
