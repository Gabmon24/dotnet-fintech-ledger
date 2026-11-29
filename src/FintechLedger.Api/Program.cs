using FintechLedger.Api.Middleware;
using FintechLedger.Infrastructure.Persistence;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Fintech Ledger & Double-Entry Accounting Engine",
        Version = "v1",
        Description = "Enterprise-grade financial transaction ledger built with .NET 8, Clean Architecture, and strict ACID double-entry invariants.",
        Contact = new OpenApiContact
        {
            Name = "Gabriel Montiel Chamorro",
            Email = "Ximter2416@gmail.com",
            Url = new Uri("https://github.com/Gabmon24")
        }
    });
});

// Clean Architecture Infrastructure Layer
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

// Global Exception Handling Middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("EnableSwagger", true))
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Fintech Ledger API v1");
        c.RoutePrefix = string.Empty; // Serve Swagger at root /
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
