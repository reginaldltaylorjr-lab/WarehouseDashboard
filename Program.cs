using Microsoft.EntityFrameworkCore;
using WarehouseDashboard.Data;
using WarehouseDashboard.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<WarehouseDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<WarehouseDbContext>();

    context.Database.Migrate();

    if (!context.Carriers.Any())
    {
        context.Carriers.AddRange(
            new Carrier
            {
                Name = "Carrier_01",
                Area = "Inbound",
                IsConnected = true,
                IsAlive = false,
                Mode = "Auto",
                LastHeartbeat = DateTime.Now.AddMinutes(-12)
            },
            new Carrier
            {
                Name = "Carrier_02",
                Area = "Outbound",
                IsConnected = true,
                IsAlive = true,
                Mode = "Auto",
                LastHeartbeat = DateTime.Now.AddSeconds(-30)
            },
            new Carrier
            {
                Name = "Carrier_03",
                Area = "Storage",
                IsConnected = false,
                IsAlive = false,
                Mode = "Manual",
                LastHeartbeat = DateTime.Now.AddHours(-1)
            }
        );

        context.Alarms.AddRange(
            new Alarm
            {
                CarrierName = "Carrier_01",
                Message = "Carrier connected but not alive",
                Severity = "High",
                CreatedAt = DateTime.Now.AddMinutes(-10),
                IsResolved = false
            },
            new Alarm
            {
                CarrierName = "Carrier_03",
                Message = "No PLC connection detected",
                Severity = "Critical",
                CreatedAt = DateTime.Now.AddMinutes(-45),
                IsResolved = false
            }
        );

        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
