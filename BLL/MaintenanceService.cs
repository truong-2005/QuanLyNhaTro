using PhanMemQuanLyNhaTro.DAL.Repositories;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.BLL;

public class MaintenanceService
{
    private readonly MaintenanceRepository _repo = new();

    public List<MaintenanceTicketDto> GetAll() => _repo.GetAll();

    public bool Create(MaintenanceTicketDto t, out string error)
    {
        error = "";
        if (t.RoomId <= 0)
        {
            error = "RoomId không hợp lệ.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(t.Title))
        {
            error = "Tiêu đề không được trống.";
            return false;
        }
        _repo.Insert(t);
        return true;
    }

    public void Update(MaintenanceTicketDto t) => _repo.Update(t);
    public void Delete(int ticketId) => _repo.Delete(ticketId);
}
