namespace WarehouseDashboard.Models
{
    public class Carrier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Area { get; set; }
        public bool IsConnected { get; set; }
        public bool IsAlive { get; set; }
        public string Mode { get; set; }
        public DateTime LastHeartbeat { get; set; }
    }
}
