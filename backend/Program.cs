using System.Reflection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddDbContext<StorageDbContext>(options =>
    options.UseInMemoryDatabase("InMemoryStorageDb"));
builder.Services.AddScoped(typeof(IStorageService<>), typeof(StorageService<>));

// Configure CORS
string[] allowedOrigins = ["http://localhost:4200", "https://localhost:4200"];

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Configure the HTTP request pipeline.
app.UseRouting();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => Results.Content(
    "<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"UTF-8\"><meta http-equiv=\"refresh\" content=\"0; url=/swagger/index.html\"><title>API Specification</title></head><body><p>Redirecting to <a href=\"http://localhost:5000/swagger/index.html\">Swagger API Specification</a>...</p></body></html>",
    "text/html"
));

app.Run();