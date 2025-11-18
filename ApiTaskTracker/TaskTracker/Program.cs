using System.Text.Json.Serialization;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.EntityFrameworkCore;
using TaskTrackerApi.Data;
using TaskTracker.Middleware;
using TaskTracker.Data;


var builder = WebApplication.CreateBuilder(args);


var allowedOrigins = new[] { "http://localhost:4200", "http://localhost:3000" };


builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});


builder.Services.AddDbContext<TaskDbContext>(options =>
options.UseInMemoryDatabase("TaskTrackerDb"));


builder.Services.AddControllers()
.AddJsonOptions(opts =>
{
    opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = HttpLoggingFields.RequestPropertiesAndHeaders | HttpLoggingFields.RequestBody | HttpLoggingFields.ResponsePropertiesAndHeaders;
    logging.RequestBodyLogLimit = 4096;
    logging.ResponseBodyLogLimit = 4096;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();


// Enable middleware
app.UseCors();
app.UseHttpLogging();


// Global exception handling middleware that returns RFC 7807 ProblemDetails
app.UseMiddleware<ExceptionHandlingMiddleware>();
// Enable Swagger middleware (in development only)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // opens /swagger
}

app.MapControllers();


// Seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TaskDbContext>();
    DbSeeder.Seed(db);
}


app.Run();