using System.IO;
using Microsoft.EntityFrameworkCore;
using HotelBediaX.API.Data;
using HotelBediaX.API.Services;


var builder = WebApplication.CreateBuilder(args);


var dbPath = Path.Combine(builder.Environment.ContentRootPath, "hotelbediax.db");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

//Cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalDev", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Add services to the container.
var useInMemory = Environment.GetEnvironmentVariable("USE_INMEMORY")?.ToLower() == "true";
if (useInMemory)
{
    builder.Services.AddSingleton<IDestinationService, InMemoryDestinationService>();
}
else
{
    builder.Services.AddScoped<IDestinationService, EfDestinationService>();
}


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("LocalDev");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
