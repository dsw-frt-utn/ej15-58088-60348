using Microsoft.EntityFrameworkCore;
using Dsw2026Ej15.Data;
using Dsw2026Ej15.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=hospital.db"));

builder.Services.AddControllers();
builder.Services.AddHealthChecks();

builder.Services.AddScoped<IPersistence, PersistenceEf>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health-check");

app.Run();