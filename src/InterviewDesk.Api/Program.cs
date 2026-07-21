using InterviewDesk.Infrastructure;
using InterviewDesk.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Services.AddControllers();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapGet("/api/health", () => Results.Ok(new { status = "Healthy" }));
app.MapControllers();

app.Run();
