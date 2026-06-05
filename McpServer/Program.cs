using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

// Configure all logs to go to stderr (stdout is used for the MCP protocol messages).
builder.Logging.ClearProviders();
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

// Add the MCP services: the transport to use (stdio) and the tools to register.
var mcpSerializerOptions = new JsonSerializerOptions
{
    TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
    WriteIndented = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
};

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<RandomNumberTools>(mcpSerializerOptions)
    .WithTools<MathTools>(mcpSerializerOptions);

// Register the same tool types for local API injection.
builder.Services.AddSingleton<RandomNumberTools>();
builder.Services.AddSingleton<MathTools>();

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.WriteIndented = true;
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.WebHost.UseUrls("http://localhost:5000");

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Ok(new
{
    service = "MCP server",
    status = "running",
    http = "/health, /api/random, /api/math/add, /api/math/multiply, /api/math/is-prime/{value}",
    mcpTools = new[] { "get_random_number", "flip_coin", "get_random_guid", "add", "multiply", "is_prime" }
}));

app.MapGet("/health", () => Results.Ok(new { status = "healthy", time = DateTime.UtcNow }));

app.MapGet("/api/random", (RandomNumberTools tools, int min = 0, int max = 100) =>
{
    try
    {
        return Results.Ok(new { value = tools.GetRandomNumber(min, max), min, max });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapGet("/api/math/add", (MathTools tools, int left, int right) =>
    Results.Ok(new { left, right, sum = tools.Add(left, right) }));

app.MapGet("/api/math/multiply", (MathTools tools, int multiplicand, int multiplier) =>
    Results.Ok(new { multiplicand, multiplier, product = tools.Multiply(multiplicand, multiplier) }));

app.MapGet("/api/math/is-prime/{value:int}", (MathTools tools, int value) =>
    Results.Ok(new { value, isPrime = tools.IsPrime(value) }));

app.MapGet("/api/tools", () => Results.Ok(new[]
{
    new { name = "get_random_number", description = "Generates a random number between min (inclusive) and max (exclusive)." },
    new { name = "flip_coin", description = "Returns a random boolean value." },
    new { name = "get_random_guid", description = "Returns a new GUID." },
    new { name = "add", description = "Adds two integers." },
    new { name = "multiply", description = "Multiplies two integers." },
    new { name = "is_prime", description = "Returns whether the provided integer is prime." }
}));

await app.RunAsync();
