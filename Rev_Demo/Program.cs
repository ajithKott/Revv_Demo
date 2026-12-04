using Rev_Demo.Models;
using Rev_Demo.Repositories;
using Rev_Demo.Services;
using Rev_Demo.Services.IServices;

var builder = WebApplication.CreateBuilder(args);

// 1. Bind MongoDbSettings from appsettings.json
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// 2. Register Repository and Service layers
builder.Services.AddSingleton<IAuctionHouseRepository, AuctionHouseRepository>();
builder.Services.AddScoped<IAuctionHouseService, AuctionHouseService>();

//Serilog.Log.Information("Services and repositroy layer registered.");

// 3. Configure CORS for Vue 3 frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});



builder.Services.AddControllers();
builder.Services.AddOpenApi();

// 4. Add Swagger Generator services
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Generates /openapi/v1.json
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Rev_Demo API v1");
    });
}

//// 5. Enable Swagger JSON and interactive Swagger UI in Development
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseCors("AllowVueFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();



