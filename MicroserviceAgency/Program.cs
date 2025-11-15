using MicroserviceAgency.Services;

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

// Configure HTTP clients for microservices
var vacancyServiceUrl = builder.Configuration["Services:VacancyServiceUrl"] ?? "http://localhost:5000";
var employerServiceUrl = builder.Configuration["Services:EmployerServiceUrl"] ?? "http://localhost:5001";

builder.Services.AddHttpClient<VacancyService>(client =>
{
    client.BaseAddress = new Uri(vacancyServiceUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("Accept", "application/json; charset=utf-8");
    client.DefaultRequestHeaders.Add("Accept-Charset", "utf-8");
});

builder.Services.AddHttpClient<EmployerService>(client =>
{
    client.BaseAddress = new Uri(employerServiceUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("Accept", "application/json; charset=utf-8");
    client.DefaultRequestHeaders.Add("Accept-Charset", "utf-8");
});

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
