namespace PhanMemQuanLyNhaTro.DTO
{
    public class ExpenseDto
    {
        public int ExpenseId { get; set; }
        public DateTime ExpenseDate { get; set; } = DateTime.Now;
        public string? Category { get; set; }
        public decimal Amount { get; set; }
        public string? Note { get; set; }
        public int? CreatedBy { get; set; }
    }
}
