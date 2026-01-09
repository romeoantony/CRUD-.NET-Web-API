using CRUD.Data;
using CRUD.Middleware;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);


var app = builder.Build();

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<LoggingMiddleware>();

app.Use(async (context, next) =>
{
    // Custom Middleware Logic
    Console.WriteLine("ExceptionHandler: Incoming Request");

    // Call the next middleware in the pipeline
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Sorry, an exception occurred.");
    }
    finally
    {
        Console.WriteLine("ExceptionHandler: Finished Processing Request");
    }
});

app.UseAuthentication();

app.UseAuthorization();



app.MapControllers();

app.Map("/hello", () => "Hello, World!");

app.Run();

