using PhanMemQuanLyNhaTro.DTO;
using PhanMemQuanLyNhaTro.UI.Utils;
namespace PhanMemQuanLyNhaTro.DAL.Repositories;

public class PaymentRepository
{
    // Payments: PaymentId, InvoiceId, Amount, PaidAt, Method, Note, CreatedBy

    public List<PaymentDto> GetByInvoice(int invoiceId)
    {
        const string sql = @"
SELECT PaymentId, InvoiceId, Amount, PaidAt, Method, Note
FROM Payments
WHERE InvoiceId=@id
ORDER BY PaidAt DESC;";
        var dt = Db.Query(sql, Db.P("@id", invoiceId));

        var list = new List<PaymentDto>();
        foreach (System.Data.DataRow r in dt.Rows)
        {
            list.Add(new PaymentDto
            {
                PaymentId = Convert.ToInt32(r["PaymentId"]),
                InvoiceId = Convert.ToInt32(r["InvoiceId"]),
                Amount = Convert.ToDecimal(r["Amount"]),
                PaidAt = Convert.ToDateTime(r["PaidAt"]),
                Method = r["Method"] as string,
                Note = r["Note"] as string
            });
        }
        return list;
    }

    public void Insert(PaymentDto p)
    {
        const string sql = @"
INSERT INTO Payments(InvoiceId, Amount, PaidAt, Method, Note, CreatedBy)
VALUES (@iid, @amt, COALESCE(@paidAt, GETDATE()), @m, @note, @cb);";
        Db.ExecuteNonQuery(sql,
            Db.P("@iid", p.InvoiceId),
            Db.P("@amt", p.Amount),
            Db.P("@paidAt", p.PaidAt == default ? null : p.PaidAt),
            Db.P("@m", p.Method),
            Db.P("@note", p.Note),
            Db.P("@cb", p.CreatedBy)
        );
    }

    public decimal SumPaid(int invoiceId)
    {
        const string sql = "SELECT ISNULL(SUM(Amount),0) FROM Payments WHERE InvoiceId=@id";
        var obj = Db.ExecuteScalar(sql, Db.P("@id", invoiceId));
        return obj == null ? 0 : Convert.ToDecimal(obj);
    }
}
