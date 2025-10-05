using Avro.Diagrams.Application;
using Avro.Diagrams.Application.Commands;
using Avro.Diagrams.Application.Queries;
using Avro.Diagrams.Domain.Entities;
using Avro.Diagrams.Domain.Enums;
using Avro.Diagrams.Infrastructure.Data;
using Avro.Diagrams.Infrastructure.Extensions;
using Avro.Diagrams.Infrastructure.Hubs;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add SignalR
builder.Services.AddSignalR();

// Configure JSON options for case-insensitive deserialization
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false));
});

// Register MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateDiagramCommand).Assembly));

// Register repositories
builder.Services.AddScoped<Avro.Diagrams.Domain.Interfaces.IDiagramRepository, Avro.Diagrams.Infrastructure.Repositories.DiagramRepository>();

// Register application options
builder.Services.AddApplicationOptions(builder.Configuration);

// Add database context using options pattern
builder.Services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
{
    var databaseOptions = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<Avro.Diagrams.Infrastructure.Options.DatabaseOptions>>().Value;
    options.UseNpgsql(databaseOptions.ConnectionString);

    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging(databaseOptions.EnableSensitiveDataLogging)
               .EnableDetailedErrors(databaseOptions.EnableDetailedErrors);
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Map diagram endpoints
app.MapPut("/api/diagrams/{id}", async (Guid id, UpdateDiagramRequest request, IMediator mediator) =>
{
    try
    {
        var command = new UpdateDiagramCommand
        {
            Id = id,
            Title = request.Title,
            Content = request.Content,
            DiagramType = request.DiagramType
        };

        await mediator.Send(command);
        return Results.NoContent();
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
})
.WithName("UpdateDiagram")
.WithOpenApi();

// Map delete diagram endpoint
app.MapDelete("/api/diagrams/{id}", async (Guid id, IMediator mediator) =>
{
    try
    {
        var command = new DeleteDiagramCommand { Id = id };
        await mediator.Send(command);
        return Results.NoContent();
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound();
    }
})
.WithName("DeleteDiagram")
.WithOpenApi();

// Map get diagram endpoint
app.MapGet("/api/diagrams/{id}", async (Guid id, IMediator mediator) =>
{
    try
    {
        var query = new GetDiagramQuery { Id = id };
        var result = await mediator.Send(query);
        return Results.Ok(result);
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound();
    }
})
.WithName("GetDiagram")
.WithOpenApi();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

app.MapHub<Avro.Diagrams.Infrastructure.Hubs.DiagramHub>("/diagramHub");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

record UpdateDiagramRequest(string Title, string Content, DiagramType DiagramType);

public partial class Program { }
