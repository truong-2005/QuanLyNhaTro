namespace PhanMemQuanLyNhaTro.DTO
{
    public class MeterReadingDto
    {
        public int MeterReadingId { get; set; }
        public int RoomId { get; set; }
        public int ServiceId { get; set; }
        public DateTime BillingMonth { get; set; } // YYYY-MM-01
        public int OldIndex { get; set; }
        public int NewIndex { get; set; }
        public DateTime ReadingDate { get; set; }
        public int? RecordedBy { get; set; }
        public string? Note { get; set; }
    }

    public class MeterReadingViewDto : MeterReadingDto
    {
        public string RoomCode { get; set; } = "";
        public string ServiceName { get; set; } = "";
        public string Unit { get; set; } = "";
        public int Usage { get; set; }
    }
}
