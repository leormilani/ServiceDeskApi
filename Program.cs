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

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();