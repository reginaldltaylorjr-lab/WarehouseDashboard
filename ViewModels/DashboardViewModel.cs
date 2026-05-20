using WarehouseDashboard.Models;

namespace WarehouseDashboard.ViewModels
{
    public class DashboardViewModel
    {
        public List<Carrier> Carriers { get; set; } = new();
        public List<Alarm> ActiveAlarms { get; set; } = new();

        public int TotalCarriers => Carriers.Count;
        public int ConnectedCarriers => Carriers.Count(c => c.IsConnected);
        public int AliveCarriers => Carriers.Count(c => c.IsAlive);
        public int ActiveAlarmCount => ActiveAlarms.Count;
    }
}
