using PhanMemQuanLyNhaTro.DAL.Repositories;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.BLL.Services
{
    public class MeterReadingService
    {
        private readonly MeterReadingRepository _repo = new MeterReadingRepository();

        public List<MeterReadingViewDto> List(int? roomId, int? serviceId, DateTime? billingMonth)
            => _repo.ListView(roomId, serviceId, billingMonth);

        public (bool ok, string msg) Add(MeterReadingDto m)
        {
            var v = Validate(m, false);
            if (!v.ok) return v;

            try
            {
                _repo.Insert(m);
                return (true, "Thêm chỉ số thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Thêm thất bại (có thể trùng Room+Service+Month): " + ex.Message);
            }
        }

        public (bool ok, string msg) Update(MeterReadingDto m)
        {
            var v = Validate(m, true);
            if (!v.ok) return v;

            try
            {
                _repo.Update(m);
                return (true, "Cập nhật chỉ số thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Cập nhật thất bại: " + ex.Message);
            }
        }

        public (bool ok, string msg) Delete(int id)
        {
            try
            {
                _repo.Delete(id);
                return (true, "Đã xóa chỉ số khỏi database.");
            }
            catch (Exception ex)
            {
                return (false, "Xóa thất bại: " + ex.Message);
            }
        }

        private static DateTime MonthFirst(DateTime d) => new DateTime(d.Year, d.Month, 1);

        private static (bool ok, string msg) Validate(MeterReadingDto m, bool isUpdate)
        {
            if (isUpdate && m.MeterReadingId <= 0) return (false, "MeterReadingId không hợp lệ.");
            if (m.RoomId <= 0) return (false, "RoomId không hợp lệ.");
            if (m.ServiceId <= 0) return (false, "ServiceId không hợp lệ.");

            m.BillingMonth = MonthFirst(m.BillingMonth);
            m.ReadingDate = m.ReadingDate.Date;

            if (m.OldIndex < 0 || m.NewIndex < 0) return (false, "Chỉ số không hợp lệ.");
            if (m.NewIndex < m.OldIndex) return (false, "NewIndex phải >= OldIndex.");
            if (m.Note != null && m.Note.Length > 200) return (false, "Note tối đa 200 ký tự.");

            return (true, "OK");
        }
    }
}
