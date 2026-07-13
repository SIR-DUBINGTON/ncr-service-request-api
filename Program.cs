using Microsoft.EntityFrameworkCore;
using ServiceRequestApi.Data;
using ServiceRequestApi.Repositories;
using ServiceRequestApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add db context to the container
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' was not found.");


// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<ServiceRequestDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 4, 0))));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<
    IServiceRequestRepository,
    ServiceRequestRepository>();

builder.Services.AddScoped<
    IServiceRequestService,
    ServiceRequestService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ServiceRequestDbContext>();

    await dbContext.Database.MigrateAsync();
}

app.Run();
