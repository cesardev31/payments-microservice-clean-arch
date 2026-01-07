using Scalar.AspNetCore;
using payments_microservice_clean_arch.Core.Domain.Interfaces;
using payments_microservice_clean_arch.Core.Application.Services;
using payments_microservice_clean_arch.Infrastructure.Persistence;
using payments_microservice_clean_arch.Infrastructure.Messaging;
using payments_microservice_clean_arch.Infrastructure.Messaging.AsyncDataServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Persistence
builder.Services.AddSingleton<MongoDbContext>(); // Mongo Client can be singleton
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// Application Services
builder.Services.AddScoped<IPaymentService, PaymentService>();

// Messaging
builder.Services.AddSingleton<IMessageBusClient, MessageBusClient>();
builder.Services.AddHostedService<MessageBusSubscriber>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => {
        options.WithTitle("API de Microservicio de Pagos (Payments)")
               .WithTheme(ScalarTheme.Moon);
    });
}

// app.UseHttpsRedirection(); // Usually disabled for internal microservices behind gateway/docker

app.UseAuthorization();

app.MapControllers();

app.Run();
