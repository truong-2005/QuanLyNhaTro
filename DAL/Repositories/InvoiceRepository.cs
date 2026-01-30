using PhanMemQuanLyNhaTro.DTO;
using PhanMemQuanLyNhaTro.UI.Utils;

namespace PhanMemQuanLyNhaTro.DAL.Repositories;

public class InvoiceRepository
{
    // Invoices: InvoiceId, RoomId, ContractId, BillingMonth, IssueDate, Total, Status, CreatedBy
    // Invoiceitems: InvoiceItemId, InvoiceId, ItemName, Quantity, UnitPrice, Amount, ServiceId, Note

    public List<InvoiceDto> GetByMonth(DateTime billingMonth)
    {
        billingMonth = new DateTime(billingMonth.Year, billingMonth.Month, 1);

        const string sql = @"
SELECT InvoiceId, RoomId, ContractId, BillingMonth, IssueDate, Total, Status
FROM Invoices
WHERE BillingMonth=@m
ORDER BY RoomId;";
        var dt = Db.Query(sql, Db.P("@m", billingMonth));

        var list = new List<InvoiceDto>();
        foreach (System.Data.DataRow r in dt.Rows)
        {
            list.Add(new InvoiceDto
            {
                InvoiceId = Convert.ToInt32(r["InvoiceId"]),
                RoomId = Convert.ToInt32(r["RoomId"]),
                ContractId = r["ContractId"] == DBNull.Value ? 0 : Convert.ToInt32(r["ContractId"]),
                BillingMonth = Convert.ToDateTime(r["BillingMonth"]),
                IssueDate = Convert.ToDateTime(r["IssueDate"]),
                Total = Convert.ToDecimal(r["Total"]),
                Status = Convert.ToString(r["Status"]) ?? "Draft"
            });
        }
        return list;
    }

    public bool Exists(int roomId, DateTime billingMonth)
    {
        billingMonth = new DateTime(billingMonth.Year, billingMonth.Month, 1);
        const string sql = "SELECT COUNT(1) FROM Invoices WHERE RoomId=@rid AND BillingMonth=@m";
        var c = Convert.ToInt32(Db.ExecuteScalar(sql, Db.P("@rid", roomId), Db.P("@m", billingMonth)) ?? 0);
        return c > 0;
    }

    public int InsertInvoice(int roomId, int? contractId, DateTime billingMonth, int? createdBy)
    {
        billingMonth = new DateTime(billingMonth.Year, billingMonth.Month, 1);

        const string sql = @"
INSERT INTO Invoices(RoomId, ContractId, BillingMonth, IssueDate, Total, Status, CreatedBy)
VALUES (@rid, @cid, @m, GETDATE(), 0, 'Draft', @cb);
SELECT SCOPE_IDENTITY();";
        var idObj = Db.ExecuteScalar(sql,
            Db.P("@rid", roomId),
            Db.P("@cid", contractId),
            Db.P("@m", billingMonth),
            Db.P("@cb", createdBy)
        );
        return Convert.ToInt32(idObj);
    }

    public void InsertItem(int invoiceId, InvoiceItemDto item)
    {
        const string sql = @"
INSERT INTO Invoiceitems(InvoiceId, ItemName, Quantity, UnitPrice, Amount, ServiceId, Note)
VALUES (@iid, @name, @qty, @price, @amt, @sid, @note);";
        Db.ExecuteNonQuery(sql,
            Db.P("@iid", invoiceId),
            Db.P("@name", item.ItemName),
            Db.P("@qty", item.Quantity),
            Db.P("@price", item.UnitPrice),
            Db.P("@amt", item.Amount),
            Db.P("@sid", item.ServiceId),
            Db.P("@note", item.Note)
        );
    }

    public int GetInvoiceIdByItem(int invoiceItemId)
    {
        const string sql = "SELECT InvoiceId FROM Invoiceitems WHERE InvoiceItemId=@id";
        var obj = Db.ExecuteScalar(sql, Db.P("@id", invoiceItemId));
        return obj == null ? 0 : Convert.ToInt32(obj);
    }

    public void DeleteItem(int invoiceItemId)
        => Db.ExecuteNonQuery("DELETE FROM Invoiceitems WHERE InvoiceItemId=@id", Db.P("@id", invoiceItemId));

    public void RecalcTotal(int invoiceId)
    {
        const string sql = @"
UPDATE Invoices
SET Total = (SELECT ISNULL(SUM(Amount),0) FROM Invoiceitems WHERE InvoiceId=@id)
WHERE InvoiceId=@id;";
        Db.ExecuteNonQuery(sql, Db.P("@id", invoiceId));
    }

    public decimal GetTotal(int invoiceId)
    {
        const string sql = "SELECT Total FROM Invoices WHERE InvoiceId=@id";
        var obj = Db.ExecuteScalar(sql, Db.P("@id", invoiceId));
        return obj == null ? 0 : Convert.ToDecimal(obj);
    }

    public void SetStatus(int invoiceId, string status)
    {
        const string sql = "UPDATE Invoices SET Status=@st WHERE InvoiceId=@id";
        Db.ExecuteNonQuery(sql, Db.P("@st", status), Db.P("@id", invoiceId));
    }
}
