using Microsoft.Data.SqlClient;
using PhanMemQuanLyNhaTro.DTO;
using PhanMemQuanLyNhaTro.UI.Utils;
using System.Data;

namespace PhanMemQuanLyNhaTro.DAL.Repositories
{
    public class ServiceRepository
    {
        public List<ServiceDto> GetAll(string? keyword = null, bool onlyActive = true)
        {
            var sql = @"
SELECT ServiceId, ServiceName, ServiceType, Unit, DefaultPrice, IsActive
FROM dbo.Services
WHERE 1=1
";
            var ps = new List<Microsoft.Data.SqlClient.SqlParameter>();

            if (onlyActive)
                sql += " AND IsActive = 1 ";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND (ServiceName LIKE @kw OR Unit LIKE @kw OR ServiceType LIKE @kw) ";
                ps.Add(Db.P("@kw", $"%{keyword.Trim()}%"));
            }

            sql += " ORDER BY ServiceName;";

            var dt = Db.Query(sql, ps.ToArray());
            var list = new List<ServiceDto>();
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public ServiceDto? GetById(int id)
        {
            const string sql = @"
SELECT ServiceId, ServiceName, ServiceType, Unit, DefaultPrice, IsActive
FROM dbo.Services
WHERE ServiceId=@id;";
            var dt = Db.Query(sql, Db.P("@id", id));
            if (dt.Rows.Count == 0) return null;
            return Map(dt.Rows[0]);
        }

        public bool NameExists(string name, int? excludeId = null)
        {
            var sql = "SELECT COUNT(1) FROM dbo.Services WHERE ServiceName=@n";
            var ps = new List<Microsoft.Data.SqlClient.SqlParameter> { Db.P("@n", name.Trim()) };

            if (excludeId.HasValue)
            {
                sql += " AND ServiceId <> @id";
                ps.Add(Db.P("@id", excludeId.Value));
            }

            var c = Convert.ToInt32(Db.ExecuteScalar(sql, ps.ToArray()) ?? 0);
            return c > 0;
        }

        public int Insert(ServiceDto s)
        {
            const string sql = @"
INSERT INTO dbo.Services(ServiceName, ServiceType, Unit, DefaultPrice, IsActive)
VALUES (@n, @t, @u, @p, 1);
SELECT SCOPE_IDENTITY();";

            var idObj = Db.ExecuteScalar(sql,
                Db.P("@n", s.ServiceName.Trim()),
                Db.P("@t", s.ServiceType),
                Db.P("@u", s.Unit),
                Db.P("@p", s.DefaultPrice)
            );

            return Convert.ToInt32(idObj);
        }

        public void Update(ServiceDto s)
        {
            const string sql = @"
UPDATE dbo.Services
SET ServiceName=@n,
    ServiceType=@t,
    Unit=@u,
    DefaultPrice=@p
WHERE ServiceId=@id;";

            Db.ExecuteNonQuery(sql,
                Db.P("@n", s.ServiceName.Trim()),
                Db.P("@t", s.ServiceType),
                Db.P("@u", s.Unit),
                Db.P("@p", s.DefaultPrice),
                Db.P("@id", s.ServiceId)
            );
        }

        // "Xóa" = disable (soft delete)
        public void Disable(int id)
        {
            const string sql = "UPDATE dbo.Services SET IsActive=0 WHERE ServiceId=@id;";
            Db.ExecuteNonQuery(sql, Db.P("@id", id));
        }

        public void Enable(int id)
        {
            const string sql = "UPDATE dbo.Services SET IsActive=1 WHERE ServiceId=@id;";
            Db.ExecuteNonQuery(sql, Db.P("@id", id));
        }

        private static ServiceDto Map(DataRow r)
        {
            return new ServiceDto
            {
                ServiceId = Convert.ToInt32(r["ServiceId"]),
                ServiceName = Convert.ToString(r["ServiceName"]) ?? "",
                ServiceType = Convert.ToString(r["ServiceType"]) ?? "Fixed",
                Unit = Convert.ToString(r["Unit"]) ?? "",
                DefaultPrice = Convert.ToDecimal(r["DefaultPrice"]),
                IsActive = Convert.ToBoolean(r["IsActive"])
            };
        }

        public bool IsUsedInRoomServices(int serviceId)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.RoomServices WHERE ServiceId=@id;";
            var c = Convert.ToInt32(Db.ExecuteScalar(sql, Db.P("@id", serviceId)) ?? 0);
            return c > 0;
        }


        // XÓA CỨNG: xóa RoomServices trước rồi xóa Services
        public void HardDeleteCascade(int serviceId)
        {
            using var cn = Db.Open();
            using var tx = cn.BeginTransaction();

            try
            {
                using (var cmd1 = new SqlCommand(
                    "DELETE FROM dbo.RoomServices WHERE ServiceId=@id;", cn, tx))
                {
                    cmd1.Parameters.Add(new SqlParameter("@id", serviceId));
                    cmd1.ExecuteNonQuery();
                }

                int rows;
                using (var cmd2 = new SqlCommand(
                    "DELETE FROM dbo.Services WHERE ServiceId=@id;", cn, tx))
                {
                    cmd2.Parameters.Add(new SqlParameter("@id", serviceId));
                    rows = cmd2.ExecuteNonQuery();
                }

                tx.Commit();

                if (rows == 0)
                    throw new Exception("Không tìm thấy dịch vụ để xóa.");
            }
            catch
            {
                try { tx.Rollback(); } catch { }
                throw;
            }
        }
    }
}
