using PhanMemQuanLyNhaTro.DAL.Repositories;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.BLL;

public class PaymentService
{
    private readonly PaymentRepository _repo = new();
    private readonly InvoiceRepository _invRepo = new();

    public List<PaymentDto> GetByInvoice(int invoiceId) => _repo.GetByInvoice(invoiceId);

    public bool AddPayment(PaymentDto p, out string error)
    {
        error = "";
        if (p.InvoiceId <= 0)
        {
            error = "InvoiceId không hợp lệ.";
            return false;
        }
        if (p.Amount <= 0)
        {
            error = "Số tiền phải > 0.";
            return false;
        }

        _repo.Insert(p);

        // cập nhật trạng thái invoice (Paid / PartPaid)
        var sumPaid = _repo.SumPaid(p.InvoiceId);
        var total = _invRepo.GetTotal(p.InvoiceId);

        if (sumPaid >= total && total > 0)
            _invRepo.SetStatus(p.InvoiceId, "Paid");
        else if (sumPaid > 0)
            _invRepo.SetStatus(p.InvoiceId, "PartPaid");

        return true;
    }
}
