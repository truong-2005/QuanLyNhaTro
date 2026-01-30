namespace PhanMemQuanLyNhaTro.DTO
{
    public class RoomDto
    {
        public int RoomId { get; set; }
        public int BuildingId { get; set; }          // NOT NULL
        public string RoomCode { get; set; } = "";   // NOT NULL (unique theo Building)
        public int Floor { get; set; } = 1;          // NOT NULL
        public int Capacity { get; set; } = 2;       // NOT NULL
        public decimal BaseRent { get; set; }        // NOT NULL
        public string Status { get; set; } = "Empty";// Empty|Occupied|Maintenance
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
