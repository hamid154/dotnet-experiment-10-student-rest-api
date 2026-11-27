using StudentApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Swagger / OpenAPI (enabled in Development only).
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
// MIDDLEWARE ORDER (request flows top to bottom, response bottom to top):
//   1. ExceptionHandlingMiddleware - FIRST, so it catches errors from
//      every middleware and controller below it.
//   2. RequestLoggingMiddleware - logs method, path and status code.
//   3. Swagger / SwaggerUI - API documentation (Development only).
//   4. MapControllers - routes requests to the API controllers.
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
