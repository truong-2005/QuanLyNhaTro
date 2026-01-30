namespace PhanMemQuanLyNhaTro.DTO
{
    public class ContractDto
    {
        public int ContractId { get; set; }
        public int RoomId { get; set; }
        public int MainTenantId { get; set; }
        public string ContractCode { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal Deposit { get; set; }
        public decimal RentPrice { get; set; }
        public byte PayDay { get; set; } = 5;
        public string Status { get; set; } = "Active"; // Active|Ended|Cancelled
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Note { get; set; }
    }

    // DTO dùng cho grid (có RoomCode, TenantName)
    public class ContractViewDto : ContractDto
    {
        public string RoomCode { get; set; } = "";
        public string MainTenantName { get; set; } = "";
    }
}
