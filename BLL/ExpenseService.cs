using PhanMemQuanLyNhaTro.DAL.Repositories;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.BLL;

public class ExpenseService
{
    private readonly ExpenseRepository _repo = new();

    public List<ExpenseDto> GetByRange(DateTime from, DateTime to) => _repo.GetByRange(from, to);

    public bool Add(ExpenseDto e, out string error)
    {
        error = "";
        if (string.IsNullOrWhiteSpace(e.Category))
        {
            error = "Loại chi phí không được trống.";
            return false;
        }
        if (e.Amount <= 0)
        {
            error = "Số tiền phải > 0.";
            return false;
        }
        _repo.Insert(e);
        return true;
    }

    public void Delete(int expenseId) => _repo.Delete(expenseId);
}
