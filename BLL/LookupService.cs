using PhanMemQuanLyNhaTro.DAL.Repositories;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.BLL.Services
{
    public class LookupService
    {
        private readonly LookupRepository _repo = new LookupRepository();
        public List<LookupItemDto> Rooms() => _repo.GetRooms();
        public List<LookupItemDto> Tenants() => _repo.GetTenants();
        public List<LookupItemDto> MeterServices() => _repo.GetMeterServices();
    }
}
