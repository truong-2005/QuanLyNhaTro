using PhanMemQuanLyNhaTro.DAL.Repositories;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.BLL.Services
{
    public class ContractService
    {
        private readonly ContractRepository _repo = new ContractRepository();

        public List<ContractViewDto> List(string? keyword, string? status)
            => _repo.ListView(keyword, status);

        public (bool ok, string msg) Add(ContractDto c)
        {
            var v = Validate(c, false);
            if (!v.ok) return v;

            if (_repo.ContractCodeExists(c.ContractCode))
                return (false, "ContractCode đã tồn tại.");

            if (_repo.HasActiveContract(c.RoomId))
                return (false, "Phòng này đang có hợp đồng Active.");

            _repo.Insert(c);
            return (true, "Thêm hợp đồng thành công.");
        }

        public (bool ok, string msg) Update(ContractDto c)
        {
            var v = Validate(c, true);
            if (!v.ok) return v;

            if (_repo.ContractCodeExists(c.ContractCode, c.ContractId))
                return (false, "ContractCode đã tồn tại (hợp đồng khác).");

            if (c.Status == "Active" && _repo.HasActiveContract(c.RoomId, c.ContractId))
                return (false, "Phòng này đang có hợp đồng Active khác.");

            _repo.Update(c);
            return (true, "Cập nhật hợp đồng thành công.");
        }

        public (bool ok, string msg) Delete(int contractId)
        {
            try
            {
                _repo.DeleteCascade(contractId);
                return (true, "Đã xóa hợp đồng khỏi database.");
            }
            catch (Exception ex)
            {
                return (false, "Xóa thất bại: " + ex.Message);
            }
        }

        private static (bool ok, string msg) Validate(ContractDto c, bool isUpdate)
        {
            if (isUpdate && c.ContractId <= 0) return (false, "ContractId không hợp lệ.");

            c.ContractCode = (c.ContractCode ?? "").Trim();
            if (c.ContractCode.Length == 0) return (false, "ContractCode không được rỗng.");

            if (c.RoomId <= 0) return (false, "RoomId không hợp lệ.");
            if (c.MainTenantId <= 0) return (false, "MainTenantId không hợp lệ.");

            if (c.RentPrice < 0) return (false, "RentPrice không hợp lệ.");
            if (c.Deposit < 0) return (false, "Deposit không hợp lệ.");

            if (c.PayDay < 1 || c.PayDay > 31) return (false, "PayDay phải từ 1..31.");

            if (c.EndDate.HasValue && c.EndDate.Value.Date < c.StartDate.Date)
                return (false, "EndDate phải >= StartDate.");

            var st = (c.Status ?? "").Trim();
            if (st != "Active" && st != "Ended" && st != "Cancelled")
                return (false, "Status chỉ: Active | Ended | Cancelled.");

            if (c.Note != null && c.Note.Length > 200) return (false, "Note tối đa 200 ký tự.");

            return (true, "OK");
        }
    }
}
