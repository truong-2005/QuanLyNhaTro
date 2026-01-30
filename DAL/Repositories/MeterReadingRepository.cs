using System.Data;
using PhanMemQuanLyNhaTro.DTO;
using PhanMemQuanLyNhaTro.UI.Utils;

namespace PhanMemQuanLyNhaTro.DAL.Repositories
{
    public class MeterReadingRepository
    {
        public List<MeterReadingViewDto> ListView(int? roomId = null, int? serviceId = null, DateTime? billingMonth = null)
        {
            var sql = @"
SELECT
    mr.MeterReadingId, mr.RoomId, r.RoomCode,
    mr.ServiceId, s.ServiceName, s.Unit,
    mr.BillingMonth, mr.OldIndex, mr.NewIndex,
    (mr.NewIndex - mr.OldIndex) AS Usage,
    mr.ReadingDate, mr.RecordedBy, mr.Note
FROM dbo.MeterReadings mr
JOIN dbo.Rooms r ON r.RoomId = mr.RoomId
JOIN dbo.Services s ON s.ServiceId = mr.ServiceId
WHERE s.ServiceType = N'Meter'
";
            var ps = new List<Microsoft.Data.SqlClient.SqlParameter>();

            if (roomId.HasValue) { sql += " AND mr.RoomId=@rid "; ps.Add(Db.P("@rid", roomId.Value)); }
            if (serviceId.HasValue) { sql += " AND mr.ServiceId=@sid "; ps.Add(Db.P("@sid", serviceId.Value)); }
            if (billingMonth.HasValue) { sql += " AND mr.BillingMonth=@bm "; ps.Add(Db.P("@bm", billingMonth.Value.Date)); }

            sql += " ORDER BY mr.BillingMonth DESC, r.RoomCode, s.ServiceName;";

            var dt = Db.Query(sql, ps.ToArray());
            var list = new List<MeterReadingViewDto>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new MeterReadingViewDto
                {
                    MeterReadingId = Convert.ToInt32(r["MeterReadingId"]),
                    RoomId = Convert.ToInt32(r["RoomId"]),
                    RoomCode = Convert.ToString(r["RoomCode"]) ?? "",
                    ServiceId = Convert.ToInt32(r["ServiceId"]),
                    ServiceName = Convert.ToString(r["ServiceName"]) ?? "",
                    Unit = Convert.ToString(r["Unit"]) ?? "",
                    BillingMonth = Convert.ToDateTime(r["BillingMonth"]),
                    OldIndex = Convert.ToInt32(r["OldIndex"]),
                    NewIndex = Convert.ToInt32(r["NewIndex"]),
                    Usage = Convert.ToInt32(r["Usage"]),
                    ReadingDate = Convert.ToDateTime(r["ReadingDate"]),
                    RecordedBy = r["RecordedBy"] == DBNull.Value ? null : (int?)Convert.ToInt32(r["RecordedBy"]),
                    Note = r["Note"] == DBNull.Value ? null : Convert.ToString(r["Note"])
                });
            }
            return list;
        }

        public int Insert(MeterReadingDto m)
        {
            const string sql = @"
INSERT INTO dbo.MeterReadings(RoomId, ServiceId, BillingMonth, OldIndex, NewIndex, ReadingDate, RecordedBy, Note)
VALUES (@rid, @sid, @bm, @old, @new, @rd, @by, @note);
SELECT SCOPE_IDENTITY();";

            var idObj = Db.ExecuteScalar(sql,
                Db.P("@rid", m.RoomId),
                Db.P("@sid", m.ServiceId),
                Db.P("@bm", m.BillingMonth.Date),
                Db.P("@old", m.OldIndex),
                Db.P("@new", m.NewIndex),
                Db.P("@rd", m.ReadingDate.Date),
                Db.P("@by", m.RecordedBy),
                Db.P("@note", m.Note)
            );
            return Convert.ToInt32(idObj);
        }

        public void Update(MeterReadingDto m)
        {
            const string sql = @"
UPDATE dbo.MeterReadings
SET RoomId=@rid,
    ServiceId=@sid,
    BillingMonth=@bm,
    OldIndex=@old,
    NewIndex=@new,
    ReadingDate=@rd,
    Note=@note
WHERE MeterReadingId=@id;";

            Db.ExecuteNonQuery(sql,
                Db.P("@rid", m.RoomId),
                Db.P("@sid", m.ServiceId),
                Db.P("@bm", m.BillingMonth.Date),
                Db.P("@old", m.OldIndex),
                Db.P("@new", m.NewIndex),
                Db.P("@rd", m.ReadingDate.Date),
                Db.P("@note", m.Note),
                Db.P("@id", m.MeterReadingId)
            );
        }

        public void Delete(int meterReadingId)
        {
            const string sql = "DELETE FROM dbo.MeterReadings WHERE MeterReadingId=@id;";
            Db.ExecuteNonQuery(sql, Db.P("@id", meterReadingId));
        }
    }
}
