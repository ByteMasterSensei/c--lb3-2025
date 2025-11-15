using Microsoft.EntityFrameworkCore;
using MicroserviceEmployer.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        options.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add DbContext with UTF-8 charset
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (!connectionString.Contains("CharSet"))
{
    connectionString += ";CharSet=utf8mb4";
}
builder.Services.AddDbContext<EmployerDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

// Ensure UTF-8 encoding for responses
app.Use(async (context, next) =>
{
    await next();
    if (context.Response.ContentType != null && context.Response.ContentType.Contains("application/json") && !context.Response.ContentType.Contains("charset"))
    {
        context.Response.ContentType = context.Response.ContentType.Replace("application/json", "application/json; charset=utf-8");
    }
});

app.UseAuthorization();
app.MapControllers();

app.Run();
