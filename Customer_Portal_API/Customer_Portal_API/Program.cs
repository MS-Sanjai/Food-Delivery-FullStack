using Customer_Portal_API.sqlHelper;
using CustomerPortal.Interface;
using CustomerPortal.Service;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCorsPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ISqlConnectionFactory, DataBasehelper>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

app.UseCors("DevCorsPolicy");
// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

/* 🔥 IMPORTANT PART — ADD THIS 🔥 */
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        @"E:\MS\imageStore\"   // 👈 SAME folder where Web Forms saves images
    ),
    RequestPath = "" // root level
});
/* 🔥 END 🔥 */

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
