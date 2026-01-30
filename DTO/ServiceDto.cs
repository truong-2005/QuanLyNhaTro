namespace PhanMemQuanLyNhaTro.DTO
{
    public class ServiceDto
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = "";
        public string ServiceType { get; set; } = "Fixed"; // Meter|Fixed|PerPerson
        public string Unit { get; set; } = "tháng";
        public decimal DefaultPrice { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
