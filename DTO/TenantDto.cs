namespace PhanMemQuanLyNhaTro.DTO
{
    public class TenantDto
    {
        public int TenantId { get; set; }
        public string FullName { get; set; } = "";
        public string? Gender { get; set; }     // Nam/Nữ/Khác
        public DateTime? DOB { get; set; }
        public string? IdNumber { get; set; }   // CCCD
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Hometown { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
