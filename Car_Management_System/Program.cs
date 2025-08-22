using Car_Management_System.Repositories;
using Car_Management_System.Services;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Car_Management_System.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();          
    

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<CarDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICarRepository,CarRepository>();
builder.Services.AddScoped<CarService>();


var app = builder.Build();              

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseStaticFiles();

app.MapControllers();

await app.StartAsync();

var server = app.Services.GetRequiredService<IServer>();
Console.WriteLine($"🚀 Server running: {server.GetType().Name}");

//app.Run();

Console.WriteLine("🚀 App is running at:");
foreach (var url in app.Urls)
{
    Console.WriteLine($"   {url}");
}

// keep the app alive
await app.WaitForShutdownAsync();

