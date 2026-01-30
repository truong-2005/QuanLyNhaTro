namespace PhanMemQuanLyNhaTro.DTO
{
    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public string? Method { get; set; }
        public string? Note { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.Now;
        public int? CreatedBy { get; set; }
    }
}
