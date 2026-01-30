namespace PhanMemQuanLyNhaTro.DTO
{
    public class MaintenanceTicketDto
    {
        public int TicketId { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public int RoomId { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public decimal? Cost { get; set; }
        public DateTime? ClosedAt { get; set; }
    }
}
