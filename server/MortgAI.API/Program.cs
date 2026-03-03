using Serilog;
using Microsoft.EntityFrameworkCore;
using MortgAI.Infrastructure.Data;
using MortgAI.Core.Interfaces;
using MortgAI.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure EF Core
builder.Services.AddDbContext<MortgAIDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
    b => b.MigrationsAssembly("MortgAI.API")));

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowElectron",
        policy => policy.WithOrigins("http://localhost:5173") // Vite dev server
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

// Dependency Injection for Engines
builder.Services.AddScoped<IOCREngine, TesseractOCREngine>();
builder.Services.AddScoped<IClassificationEngine, ClassificationEngine>();
builder.Services.AddScoped<IExtractionEngine, RegexExtractionEngine>();
builder.Services.AddScoped<IRuleEngine, JsonRuleEngine>();
builder.Services.AddScoped<IExportEngine, ExportEngine>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseCors("AllowElectron");
app.UseAuthorization();
app.MapControllers();

try
{
    Log.Information("Starting MortgAI Indexer API on http://localhost:5000");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
