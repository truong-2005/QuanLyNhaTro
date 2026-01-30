using PhanMemQuanLyNhaTro.DAL.Repositories;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.BLL.Services
{
    public class ServiceService
    {
        private readonly ServiceRepository _repo = new ServiceRepository();
        private static readonly HashSet<string> AllowedTypes = new() { "Meter", "Fixed", "PerPerson" };

        public List<ServiceDto> GetAll(string? keyword = null, bool onlyActive = true)
            => _repo.GetAll(keyword, onlyActive);

        public (bool ok, string msg) Add(ServiceDto s)
        {
            var v = Validate(s, false);
            if (!v.ok) return v;

            if (_repo.NameExists(s.ServiceName))
                return (false, "ServiceName đã tồn tại.");

            _repo.Insert(s);
            return (true, "Thêm dịch vụ thành công.");
        }

        public (bool ok, string msg) Update(ServiceDto s)
        {
            var v = Validate(s, true);
            if (!v.ok) return v;

            if (_repo.NameExists(s.ServiceName, s.ServiceId))
                return (false, "ServiceName đã tồn tại (dịch vụ khác).");

            _repo.Update(s);
            return (true, "Cập nhật dịch vụ thành công.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            try
            {
                // Xóa cứng + xóa các RoomServices liên quan
                _repo.HardDeleteCascade(id);
                return (true, "Đã xóa thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Xóa thất bại: " + ex.Message);
            }
        }

        

        private static (bool ok, string msg) Validate(ServiceDto s, bool isUpdate)
        {
            if (isUpdate && s.ServiceId <= 0) return (false, "ServiceId không hợp lệ.");

            s.ServiceName = (s.ServiceName ?? "").Trim();
            if (s.ServiceName.Length == 0) return (false, "Tên dịch vụ không được rỗng.");

            s.ServiceType = (s.ServiceType ?? "").Trim();
            if (!AllowedTypes.Contains(s.ServiceType))
                return (false, "ServiceType chỉ được: Meter | Fixed | PerPerson.");

            s.Unit = (s.Unit ?? "").Trim();
            if (s.Unit.Length == 0) return (false, "Unit không được rỗng.");

            if (s.DefaultPrice < 0) return (false, "DefaultPrice không hợp lệ.");

            return (true, "OK");
        }
    }
}
