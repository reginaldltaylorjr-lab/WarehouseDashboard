using Microsoft.EntityFrameworkCore;
using WarehouseDashboard.Models;

namespace WarehouseDashboard.Data
{
    public class WarehouseDbContext : DbContext
    {
        public WarehouseDbContext(DbContextOptions<WarehouseDbContext> options)
            :base(options)
        {
        }

        public DbSet<Carrier> Carriers { get; set; }
        public DbSet<Alarm> Alarms { get; set; }
    }
}
