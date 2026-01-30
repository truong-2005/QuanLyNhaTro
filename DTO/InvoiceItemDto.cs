namespace PhanMemQuanLyNhaTro.DTO
{
    public class InvoiceItemDto
    {
        public int ServiceId { get; set; }
        public string ItemName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
        public string? Note { get; set; }
    }
}
