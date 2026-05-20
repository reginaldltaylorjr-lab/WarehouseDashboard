using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WarehouseDashboard.Data;
using WarehouseDashboard.Models;
using WarehouseDashboard.ViewModels;

namespace WarehouseDashboard.Controllers
{
    public class HomeController : Controller
    {
        private readonly WarehouseDbContext _context;
        
        public HomeController(WarehouseDbContext context)
        {
            _context = context;
        }


        public IActionResult Index(string searchTerm, string areaFilter, string statusFilter)
        {
            var carriers = _context.Carriers.ToList();

            var alarms = _context.Alarms
                .Where(a => !a.IsResolved)
                .ToList();

            if (!string.IsNullOrWhiteSpace(searchTerm) )
            {
                carriers = carriers
                    .Where(c => c.Name != null && 
                        c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(areaFilter) )
            {
                carriers = carriers
                    .Where(c => c.Area != null && c.Area == areaFilter)
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(statusFilter))
            {
                if (statusFilter == "Connected")
                {
                    carriers = carriers.Where(c => c.IsConnected).ToList();
                }
                else if (statusFilter == "Disconnected")
                {
                    carriers = carriers.Where(c => !c.IsConnected).ToList();
                }
                else if (statusFilter == "Alive")
                {
                    carriers = carriers.Where(c => c.IsAlive).ToList();
                }
                else if (statusFilter == "NotAlive")
                {
                    carriers = carriers.Where(c => !c.IsAlive).ToList();
                }
            }

            var viewModel = new DashboardViewModel
            {
                Carriers = carriers,
                ActiveAlarms = alarms
                //ActiveAlarms = alarms.Where(a => !a.IsResolved).ToList()
            };

            return View(viewModel);
        }
    }
}
