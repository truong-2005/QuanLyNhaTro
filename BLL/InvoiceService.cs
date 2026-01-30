using PhanMemQuanLyNhaTro.DAL.Repositories;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.BLL;

public class InvoiceService
{
    private readonly InvoiceRepository _repo = new();

    public List<InvoiceDto> GetByMonth(DateTime billingMonth)
        => _repo.GetByMonth(new DateTime(billingMonth.Year, billingMonth.Month, 1));

    public int CreateEmptyInvoice(int roomId, int? contractId, DateTime billingMonth, int? createdBy, out string error)
    {
        error = "";
        if (roomId <= 0)
        {
            error = "RoomId không hợp lệ.";
            return 0;
        }

        billingMonth = new DateTime(billingMonth.Year, billingMonth.Month, 1);

        if (_repo.Exists(roomId, billingMonth))
        {
            error = "Hóa đơn tháng này của phòng đã tồn tại.";
            return 0;
        }

        return _repo.InsertInvoice(roomId, contractId, billingMonth, createdBy);
    }

    public void AddItem(int invoiceId, InvoiceItemDto item)
    {
        _repo.InsertItem(invoiceId, item);
        _repo.RecalcTotal(invoiceId);
    }

    public void RemoveItem(int invoiceItemId)
    {
        var invoiceId = _repo.GetInvoiceIdByItem(invoiceItemId);
        _repo.DeleteItem(invoiceItemId);
        if (invoiceId > 0) _repo.RecalcTotal(invoiceId);
    }

    public void SetStatus(int invoiceId, string status) => _repo.SetStatus(invoiceId, status);
}
