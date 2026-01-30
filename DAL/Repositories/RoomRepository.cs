using System.Data;
using PhanMemQuanLyNhaTro.DTO;
using PhanMemQuanLyNhaTro.UI.Utils;

namespace PhanMemQuanLyNhaTro.DAL.Repositories
{
    public class RoomRepository
    {
        public List<RoomDto> GetAll(string? keyword = null, string? status = null, int? buildingId = null)
        {
            var sql = @"
SELECT RoomId, BuildingId, RoomCode, Floor, Capacity, BaseRent, Status, Note, CreatedAt
FROM dbo.Rooms
WHERE 1=1
";
            var ps = new List<Microsoft.Data.SqlClient.SqlParameter>();

            if (buildingId.HasValue && buildingId.Value > 0)
            {
                sql += " AND BuildingId = @bid ";
                ps.Add(Db.P("@bid", buildingId.Value));
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND RoomCode LIKE @kw ";
                ps.Add(Db.P("@kw", $"%{keyword.Trim()}%"));
            }

            if (!string.IsNullOrWhiteSpace(status) && status != "All")
            {
                sql += " AND Status = @st ";
                ps.Add(Db.P("@st", status));
            }

            sql += " ORDER BY BuildingId, RoomCode;";

            var dt = Db.Query(sql, ps.ToArray());
            var list = new List<RoomDto>();
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public RoomDto? GetById(int id)
        {
            const string sql = @"
SELECT RoomId, BuildingId, RoomCode, Floor, Capacity, BaseRent, Status, Note, CreatedAt
FROM dbo.Rooms
WHERE RoomId=@id;";
            var dt = Db.Query(sql, Db.P("@id", id));
            if (dt.Rows.Count == 0) return null;
            return Map(dt.Rows[0]);
        }

        public bool RoomCodeExists(int buildingId, string roomCode, int? excludeRoomId = null)
        {
            var sql = @"SELECT COUNT(1) FROM dbo.Rooms WHERE BuildingId=@bid AND RoomCode=@code";
            var ps = new List<Microsoft.Data.SqlClient.SqlParameter>
            {
                Db.P("@bid", buildingId),
                Db.P("@code", roomCode.Trim())
            };

            if (excludeRoomId.HasValue)
            {
                sql += " AND RoomId <> @id";
                ps.Add(Db.P("@id", excludeRoomId.Value));
            }

            var c = Convert.ToInt32(Db.ExecuteScalar(sql, ps.ToArray()) ?? 0);
            return c > 0;
        }

        public int Insert(RoomDto room)
        {
            const string sql = @"
INSERT INTO dbo.Rooms(BuildingId, RoomCode, Floor, Capacity, BaseRent, Status, Note)
VALUES (@bid, @code, @floor, @cap, @rent, @st, @note);
SELECT SCOPE_IDENTITY();";

            var idObj = Db.ExecuteScalar(sql,
                Db.P("@bid", room.BuildingId),
                Db.P("@code", room.RoomCode.Trim()),
                Db.P("@floor", room.Floor),
                Db.P("@cap", room.Capacity),
                Db.P("@rent", room.BaseRent),
                Db.P("@st", room.Status),
                Db.P("@note", room.Note)
            );

            return Convert.ToInt32(idObj);
        }

        public void Update(RoomDto room)
        {
            const string sql = @"
UPDATE dbo.Rooms
SET BuildingId=@bid,
    RoomCode=@code,
    Floor=@floor,
    Capacity=@cap,
    BaseRent=@rent,
    Status=@st,
    Note=@note
WHERE RoomId=@id;";

            Db.ExecuteNonQuery(sql,
                Db.P("@bid", room.BuildingId),
                Db.P("@code", room.RoomCode.Trim()),
                Db.P("@floor", room.Floor),
                Db.P("@cap", room.Capacity),
                Db.P("@rent", room.BaseRent),
                Db.P("@st", room.Status),
                Db.P("@note", room.Note),
                Db.P("@id", room.RoomId)
            );
        }

        public void Delete(int roomId)
        {
            const string sql = "DELETE FROM dbo.Rooms WHERE RoomId=@id;";
            Db.ExecuteNonQuery(sql, Db.P("@id", roomId));
        }

        private static RoomDto Map(DataRow r)
        {
            return new RoomDto
            {
                RoomId = Convert.ToInt32(r["RoomId"]),
                BuildingId = Convert.ToInt32(r["BuildingId"]),
                RoomCode = Convert.ToString(r["RoomCode"]) ?? "",
                Floor = Convert.ToInt32(r["Floor"]),
                Capacity = Convert.ToInt32(r["Capacity"]),
                BaseRent = Convert.ToDecimal(r["BaseRent"]),
                Status = Convert.ToString(r["Status"]) ?? "Empty",
                Note = r["Note"] == DBNull.Value ? null : Convert.ToString(r["Note"]),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }
    }
}
