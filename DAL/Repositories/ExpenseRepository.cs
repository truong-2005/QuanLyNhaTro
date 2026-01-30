using PhanMemQuanLyNhaTro.DTO;
using PhanMemQuanLyNhaTro.UI.Utils;

namespace PhanMemQuanLyNhaTro.DAL.Repositories;

public class ExpenseRepository
{
    // Expenses: ExpenseId, Category, Amount, ExpenseDate, Note, CreatedBy

    public List<ExpenseDto> GetByRange(DateTime from, DateTime to)
    {
        const string sql = @"
SELECT ExpenseId, Category, Amount, ExpenseDate, Note
FROM Expenses
WHERE ExpenseDate >= @f AND ExpenseDate < DATEADD(day,1,@t)
ORDER BY ExpenseDate DESC;";
        var dt = Db.Query(sql, Db.P("@f", from.Date), Db.P("@t", to.Date));

        var list = new List<ExpenseDto>();
        foreach (System.Data.DataRow r in dt.Rows)
        {
            list.Add(new ExpenseDto
            {
                ExpenseId = Convert.ToInt32(r["ExpenseId"]),
                Category = Convert.ToString(r["Category"]) ?? "",
                Amount = Convert.ToDecimal(r["Amount"]),
                ExpenseDate = Convert.ToDateTime(r["ExpenseDate"]),
                Note = r["Note"] as string
            });
        }
        return list;
    }

    public void Insert(ExpenseDto e)
    {
        const string sql = @"
INSERT INTO Expenses(Category, Amount, ExpenseDate, Note, CreatedBy)
VALUES (@c, @a, @d, @note, @cb);";
        Db.ExecuteNonQuery(sql,
            Db.P("@c", e.Category),
            Db.P("@a", e.Amount),
            Db.P("@d", e.ExpenseDate.Date),
            Db.P("@note", e.Note),
            Db.P("@cb", e.CreatedBy)
        );
    }

    public void Delete(int expenseId)
        => Db.ExecuteNonQuery("DELETE FROM Expenses WHERE ExpenseId=@id", Db.P("@id", expenseId));
}
