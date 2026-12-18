using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using ServiceDeskApi.Data;
using ServiceDeskApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=servicedesk.db";

builder.Services.AddDbContext<ServiceDeskDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<IChamadoService, ChamadoService>();

builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

app.UseStatusCodePages();

app.UseHttpsRedirection();

app.UseAuthorization();

if (app.Environment.IsDevelopment()) { app.MapOpenApi(); }

app.MapControllers();

app.Run();