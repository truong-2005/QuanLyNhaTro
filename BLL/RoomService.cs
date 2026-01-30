using PhanMemQuanLyNhaTro.DAL.Repositories;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.BLL.Services
{
    public class RoomService
    {
        private readonly RoomRepository _repo = new RoomRepository();
        private readonly ContractRepository _contractRepo = new ContractRepository();

        private static readonly HashSet<string> AllowedStatus = new()
        {
            "Empty", "Occupied", "Maintenance"
        };

        public List<RoomDto> GetAll(string? keyword = null, string? status = null, int? buildingId = null)
            => _repo.GetAll(keyword, status, buildingId);

        public (bool ok, string msg) Add(RoomDto room)
        {
            var v = Validate(room, isUpdate: false);
            if (!v.ok) return v;

            if (_repo.RoomCodeExists(room.BuildingId, room.RoomCode))
                return (false, "Trùng phòng: (BuildingId, RoomCode) đã tồn tại.");

            try
            {
                _repo.Insert(room);
                return (true, "Thêm phòng thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi thêm phòng: " + ex.Message);
            }
        }

        public (bool ok, string msg) Update(RoomDto room)
        {
            var v = Validate(room, isUpdate: true);
            if (!v.ok) return v;

            if (_repo.RoomCodeExists(room.BuildingId, room.RoomCode, room.RoomId))
                return (false, "Trùng phòng: (BuildingId, RoomCode) đã tồn tại (phòng khác).");

            try
            {
                _repo.Update(room);
                return (true, "Cập nhật phòng thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi cập nhật: " + ex.Message);
            }
        }

        public (bool ok, string msg) Delete(int roomId)
        {
            // chặn nếu có hợp đồng active (theo repo của bạn)
            if (_contractRepo.HasActiveContract(roomId))
                return (false, "Phòng đang có hợp đồng Active, không thể xóa.");

            try
            {
                _repo.Delete(roomId);
                return (true, "Xóa phòng thành công.");
            }
            catch (Exception ex)
            {
                // nếu DB có FK từ Contracts -> Rooms thì delete sẽ fail -> báo rõ
                return (false, "Không thể xóa (có dữ liệu liên quan). Chi tiết: " + ex.Message);
            }
        }

        private static (bool ok, string msg) Validate(RoomDto room, bool isUpdate)
        {
            if (isUpdate && room.RoomId <= 0) return (false, "RoomId không hợp lệ.");
            if (room.BuildingId <= 0) return (false, "BuildingId bắt buộc (>0).");

            room.RoomCode = (room.RoomCode ?? "").Trim();
            if (room.RoomCode.Length == 0) return (false, "RoomCode không được rỗng.");

            if (room.Floor <= 0) return (false, "Floor phải >= 1.");
            if (room.Capacity <= 0) return (false, "Capacity phải >= 1.");
            if (room.BaseRent < 0) return (false, "BaseRent không hợp lệ.");

            room.Status = (room.Status ?? "Empty").Trim();
            if (!AllowedStatus.Contains(room.Status))
                return (false, "Status chỉ được: Empty | Occupied | Maintenance.");

            if (room.Note != null && room.Note.Length > 200)
                return (false, "Note tối đa 200 ký tự.");

            return (true, "OK");
        }
    }
}
