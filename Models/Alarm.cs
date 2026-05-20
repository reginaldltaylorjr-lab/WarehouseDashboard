namespace WarehouseDashboard.Models
{
    public class Alarm
    {
        public int Id { get; set; }
        public string CarrierName { get; set; }
        public string Message { get; set; }
        public string Severity { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsResolved { get; set; }

    }
}
