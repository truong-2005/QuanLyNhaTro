using PhanMemQuanLyNhaTro.DAL.Repositories;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.BLL.Services
{
    public class TenantService
    {
        private readonly TenantRepository _repo = new TenantRepository();

        public List<TenantDto> GetAll(string? keyword = null) => _repo.GetAll(keyword);

        public (bool ok, string msg) Add(TenantDto t)
        {
            var v = Validate(t, isUpdate: false);
            if (!v.ok) return v;

            if (_repo.IdNumberExists(t.IdNumber ?? ""))
                return (false, "CCCD/IdNumber đã tồn tại.");

            _repo.Insert(t);
            return (true, "Thêm khách thuê thành công.");
        }

        public (bool ok, string msg) Update(TenantDto t)
        {
            var v = Validate(t, isUpdate: true);
            if (!v.ok) return v;

            if (_repo.IdNumberExists(t.IdNumber ?? "", t.TenantId))
                return (false, "CCCD/IdNumber đã tồn tại (khách khác).");

            _repo.Update(t);
            return (true, "Cập nhật khách thuê thành công.");
        }

        public (bool ok, string msg) Delete(int tenantId)
        {
            if (_repo.HasRelatedContract(tenantId))
                return (false, "Khách thuê đang liên quan hợp đồng, không thể xóa.");

            try
            {
                _repo.Delete(tenantId);
                return (true, "Xóa khách thuê thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Không thể xóa (có dữ liệu liên quan). Chi tiết: " + ex.Message);
            }
        }

        private static (bool ok, string msg) Validate(TenantDto t, bool isUpdate)
        {
            if (isUpdate && t.TenantId <= 0) return (false, "TenantId không hợp lệ.");

            t.FullName = (t.FullName ?? "").Trim();
            if (t.FullName.Length == 0) return (false, "Họ tên không được rỗng.");

            if (t.Note != null && t.Note.Length > 200) return (false, "Note tối đa 200 ký tự.");

            // chuẩn hóa null/empty
            t.Gender = string.IsNullOrWhiteSpace(t.Gender) ? null : t.Gender.Trim();
            t.IdNumber = string.IsNullOrWhiteSpace(t.IdNumber) ? null : t.IdNumber.Trim();
            t.Phone = string.IsNullOrWhiteSpace(t.Phone) ? null : t.Phone.Trim();
            t.Email = string.IsNullOrWhiteSpace(t.Email) ? null : t.Email.Trim();
            t.Hometown = string.IsNullOrWhiteSpace(t.Hometown) ? null : t.Hometown.Trim();

            return (true, "OK");
        }
    }
}
