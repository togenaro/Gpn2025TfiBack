using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Backend_V02.Data.Repositories;
using Backend_V02.Domain.Interfaces;
using Backend_V02.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IRepository, Persistencia>();
builder.Services.AddScoped<TurnoManagementService>();
builder.Services.AddScoped<PacienteManagementService>();
builder.Services.AddScoped<EspecialistaManagementService>();
builder.Services.AddScoped<ChatbotService>();

builder.WebHost.UseUrls("http://0.0.0.0:5000", "https://0.0.0.0:5001");

var app = builder.Build();

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
    app.UseSwagger();
    app.UseSwaggerUI();
// }

// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

var sessionFilePath = Path.Combine("..", "Backend_V02.Data", "Sources", "chatbot_sesionActuals.json");
if (File.Exists(sessionFilePath))
{
    File.Delete(sessionFilePath);
}

app.Run();
