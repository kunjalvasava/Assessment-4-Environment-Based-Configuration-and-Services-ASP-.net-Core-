using MyAwesomeApp.Middleware;
using MyAwesomeApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Task 3: Register custom service using Dependency Injection
builder.Services.AddScoped<IMyCustomService, MyCustomService>();

var app = builder.Build();

// Task 6: Register custom middleware
app.UseMiddleware<RequestPathLoggingMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();