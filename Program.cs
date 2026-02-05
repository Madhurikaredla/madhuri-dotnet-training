// Create a builder for the web application
using SampleApp.Api.Services;
using SampleApp.Api.Data;
using Microsoft.EntityFrameworkCore;
using SampleApp.Api.Repositories;
using SampleApp.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to support controllers
builder.Services.AddControllers();
// Add services for minimal API endpoint discovery (Swagger docs, not UI)
builder.Services.AddEndpointsApiExplorer();

// Add Swagger generator for API documentation and UI
builder.Services.AddSwaggerGen();

// add services for dependency injection
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICustomerServiceDB, CustomerDBService>();

// add repositories for dependency injection
builder.Services.AddScoped<ICustomerDBRepository, CustomerDBRepository>();

builder.Services.AddDbContext<ApplicationDbContext>(
    options  => options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
        )
);

// Build the web application
var app = builder.Build();

// Enable middleware to serve generated Swagger as a JSON endpoint
app.UseSwagger();
// Enable middleware to serve Swagger UI
app.UseSwaggerUI();
// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();
// Enable authorization middleware
app.UseAuthorization();
// Map controller routes
app.MapControllers();
// Run the application
app.Run();

