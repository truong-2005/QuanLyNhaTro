using PhanMemQuanLyNhaTro.DTO;
using PhanMemQuanLyNhaTro.UI.Utils;

namespace PhanMemQuanLyNhaTro.DAL.Repositories;

public class MaintenanceRepository
{
    // MaintenanceTickets: TicketId, RoomId, Title, Description, Status, Priority, CreatedAt, ClosedAt, Cost, Note

    public List<MaintenanceTicketDto> GetAll()
    {
        const string sql = @"
SELECT TicketId, RoomId, Title, Description, Status, Priority, CreatedAt, ClosedAt, Cost, Note
FROM MaintenanceTickets
ORDER BY CreatedAt DESC;";
        var dt = Db.Query(sql);

        var list = new List<MaintenanceTicketDto>();
        foreach (System.Data.DataRow r in dt.Rows)
        {
            list.Add(new MaintenanceTicketDto
            {
                TicketId = Convert.ToInt32(r["TicketId"]),
                RoomId = Convert.ToInt32(r["RoomId"]),
                Title = Convert.ToString(r["Title"]) ?? "",
                Description = r["Description"] as string,
                Status = Convert.ToString(r["Status"]) ?? "Open",
                Priority = r["Priority"] as string,
                CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                ClosedAt = r["ClosedAt"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(r["ClosedAt"]),
                Cost = r["Cost"] == DBNull.Value ? 0 : Convert.ToDecimal(r["Cost"]),
                Note = r["Note"] as string
            });
        }
        return list;
    }

    public void Insert(MaintenanceTicketDto t)
    {
        const string sql = @"
INSERT INTO MaintenanceTickets(RoomId, Title, Description, Status, Priority, CreatedAt, ClosedAt, Cost, Note)
VALUES (@rid, @title, @des, @st, @pr, GETDATE(), @closed, @cost, @note);";
        Db.ExecuteNonQuery(sql,
            Db.P("@rid", t.RoomId),
            Db.P("@title", t.Title),
            Db.P("@des", t.Description),
            Db.P("@st", t.Status),
            Db.P("@pr", t.Priority),
            Db.P("@closed", t.ClosedAt),
            Db.P("@cost", t.Cost),
            Db.P("@note", t.Note)
        );
    }

    public void Update(MaintenanceTicketDto t)
    {
        const string sql = @"
UPDATE MaintenanceTickets
SET RoomId=@rid, Title=@title, Description=@des, Status=@st, Priority=@pr,
    ClosedAt=@closed, Cost=@cost, Note=@note
WHERE TicketId=@id;";
        Db.ExecuteNonQuery(sql,
            Db.P("@id", t.TicketId),
            Db.P("@rid", t.RoomId),
            Db.P("@title", t.Title),
            Db.P("@des", t.Description),
            Db.P("@st", t.Status),
            Db.P("@pr", t.Priority),
            Db.P("@closed", t.ClosedAt),
            Db.P("@cost", t.Cost),
            Db.P("@note", t.Note)
        );
    }

    public void Delete(int ticketId)
        => Db.ExecuteNonQuery("DELETE FROM MaintenanceTickets WHERE TicketId=@id", Db.P("@id", ticketId));
}
