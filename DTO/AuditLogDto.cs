namespace PhanMemQuanLyNhaTro.DTO
{
    public class AuditLogDto
    {
        public int AuditLogId { get; set; }
        public int UserId { get; set; }
        public string Action { get; set; } = "";
        public string Entity { get; set; } = "";
        public int EntityId { get; set; }
        public string? Detail { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
