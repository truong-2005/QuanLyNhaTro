namespace PhanMemQuanLyNhaTro.DTO
{
    public class ContractMemberDto
    {
        public int ContractMemberId { get; set; }
        public int ContractId { get; set; }
        public int TenantId { get; set; }
        public DateTime MoveInDate { get; set; }
        public DateTime? MoveOutDate { get; set; }
        public bool IsMain { get; set; }
    }
}
