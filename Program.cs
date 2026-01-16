using Orchestrator;
using Repositories;
using Services.Crypto;
using Services.Finacle;
using Services.Processing;
using Services.Vendor;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddHttpClient<IVendorSalaryClient, VendorSalaryClient>(c =>
{
    c.BaseAddress = new Uri("https://vendor-api/");
    c.Timeout = TimeSpan.FromSeconds(30);
});


builder.Services.AddScoped<ISalaryOrchestrator, SalaryOrchestrator>();
builder.Services.AddScoped<ISalaryProcessor, SalaryProcessor>();

builder.Services.AddScoped<IVendorSalaryClient, VendorSalaryClient>();
builder.Services.AddScoped<ICryptoService, CryptoService>();
builder.Services.AddScoped<IFinacleClient, FinacleClient>();

builder.Services.AddScoped<ISalaryRepository, OracleSalaryRepository>();
builder.Services.AddScoped<IJobRepository, OracleJobRepository>();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
