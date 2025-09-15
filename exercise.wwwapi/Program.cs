using exercise.wwwapi.EndPoints;
using exercise.wwwapi.Models;
using exercise.wwwapi.Repository;
using Microsoft.AspNetCore.StaticFiles;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddScoped<IDatabaseRepository<Todo>, DatabaseRepository<Todo>>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Static files
app.UseDefaultFiles();  // index.html
app.UseStaticFiles();   // wwwroot

// CORS
app.UseCors("AllowAll");

// Swagger (in dev)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//  Minimal API endpoints (like /api/todos)
app.ConfigureTodoAPI();

// Optional: use controllers if needed
app.MapControllers();

//  Fallback to index.html for frontend routes
app.MapFallbackToFile("index.html");

// Redirect HTTP to HTTPS
app.UseHttpsRedirection();

app.Run(); //  Only one Run() — at the end
