namespace PhanMemQuanLyNhaTro.DTO
{
    public class InvoiceDto
    {
        public int InvoiceId { get; set; }
        public int ContractId { get; set; }
        public int RoomId { get; set; }
        public DateTime BillingMonth { get; set; }
        public DateTime IssueDate { get; set; } = DateTime.Now;
        public string? Status { get; set; }
        public decimal Total { get; set; }
    }
}
