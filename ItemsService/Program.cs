using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ItemsService.Data;
using ItemsService.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ItemsContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ItemsContext")));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(o =>
{ o.AddPolicy("_myAllowSpecificOrigins", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()); });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ItemsContext>();
    db.Database.EnsureCreated();
    if (!db.Items.Any())
    {
        db.Items.AddRange(
            new Item { Name = "Gaming PC RTX 4070", Category = "Desktop", Brand = "PCStore", Description = "Intel Core i7, 32GB RAM, 1TB SSD, RTX 4070", Price = 7499, Stock = 10, Image = "gamingpc.png" },
            new Item { Name = "Dell XPS 15", Category = "Laptop", Brand = "Dell", Description = "Intel Core i9, 16GB RAM, 512GB SSD, 15.6 inch", Price = 6999, Stock = 8, Image = "laptop.png" },
            new Item { Name = "Samsung 27 inch Monitor", Category = "Monitor", Brand = "Samsung", Description = "27 inch QHD 165Hz gaming monitor", Price = 1299, Stock = 15, Image = "monitor.png" },
            new Item { Name = "Logitech Mechanical Keyboard", Category = "Accessories", Brand = "Logitech", Description = "RGB mechanical keyboard", Price = 399, Stock = 25, Image = "keyboard.png" },
            new Item { Name = "NVIDIA RTX 4080 GPU", Category = "Components", Brand = "NVIDIA", Description = "16GB GDDR6X graphics card", Price = 4599, Stock = 5, Image = "gpu.png" }
        );
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("_myAllowSpecificOrigins");

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
