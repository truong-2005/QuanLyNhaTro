using System.Data;
using PhanMemQuanLyNhaTro.DTO;
using PhanMemQuanLyNhaTro.UI.Utils;

namespace PhanMemQuanLyNhaTro.DAL.Repositories
{
    public class TenantRepository
    {
        public List<TenantDto> GetAll(string? keyword = null)
        {
            var sql = @"
SELECT TenantId, FullName, Gender, DOB, IdNumber, Phone, Email, Hometown, Note, CreatedAt
FROM dbo.Tenants
WHERE 1=1
";
            var ps = new List<Microsoft.Data.SqlClient.SqlParameter>();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += @"
AND (
    FullName LIKE @kw OR
    Phone LIKE @kw OR
    IdNumber LIKE @kw OR
    Email LIKE @kw
)
";
                ps.Add(Db.P("@kw", $"%{keyword.Trim()}%"));
            }

            sql += " ORDER BY CreatedAt DESC;";

            var dt = Db.Query(sql, ps.ToArray());
            var list = new List<TenantDto>();
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public TenantDto? GetById(int id)
        {
            const string sql = @"
SELECT TenantId, FullName, Gender, DOB, IdNumber, Phone, Email, Hometown, Note, CreatedAt
FROM dbo.Tenants
WHERE TenantId=@id;";
            var dt = Db.Query(sql, Db.P("@id", id));
            if (dt.Rows.Count == 0) return null;
            return Map(dt.Rows[0]);
        }

        public bool IdNumberExists(string idNumber, int? excludeTenantId = null)
        {
            idNumber = (idNumber ?? "").Trim();
            if (idNumber.Length == 0) return false;

            var sql = "SELECT COUNT(1) FROM dbo.Tenants WHERE IdNumber=@cccd";
            var ps = new List<Microsoft.Data.SqlClient.SqlParameter> { Db.P("@cccd", idNumber) };

            if (excludeTenantId.HasValue)
            {
                sql += " AND TenantId <> @id";
                ps.Add(Db.P("@id", excludeTenantId.Value));
            }

            var c = Convert.ToInt32(Db.ExecuteScalar(sql, ps.ToArray()) ?? 0);
            return c > 0;
        }

        public int Insert(TenantDto t)
        {
            const string sql = @"
INSERT INTO dbo.Tenants(FullName, Gender, DOB, IdNumber, Phone, Email, Hometown, Note)
VALUES (@fn, @g, @dob, @cccd, @ph, @em, @ht, @note);
SELECT SCOPE_IDENTITY();";

            var idObj = Db.ExecuteScalar(sql,
                Db.P("@fn", t.FullName),
                Db.P("@g", t.Gender),
                Db.P("@dob", t.DOB),
                Db.P("@cccd", t.IdNumber),
                Db.P("@ph", t.Phone),
                Db.P("@em", t.Email),
                Db.P("@ht", t.Hometown),
                Db.P("@note", t.Note)
            );

            return Convert.ToInt32(idObj);
        }

        public void Update(TenantDto t)
        {
            const string sql = @"
UPDATE dbo.Tenants
SET FullName=@fn,
    Gender=@g,
    DOB=@dob,
    IdNumber=@cccd,
    Phone=@ph,
    Email=@em,
    Hometown=@ht,
    Note=@note
WHERE TenantId=@id;";

            Db.ExecuteNonQuery(sql,
                Db.P("@fn", t.FullName),
                Db.P("@g", t.Gender),
                Db.P("@dob", t.DOB),
                Db.P("@cccd", t.IdNumber),
                Db.P("@ph", t.Phone),
                Db.P("@em", t.Email),
                Db.P("@ht", t.Hometown),
                Db.P("@note", t.Note),
                Db.P("@id", t.TenantId)
            );
        }

        public void Delete(int tenantId)
        {
            const string sql = "DELETE FROM dbo.Tenants WHERE TenantId=@id;";
            Db.ExecuteNonQuery(sql, Db.P("@id", tenantId));
        }

        public bool HasRelatedContract(int tenantId)
        {
            // nếu DB bạn có Contracts/ContractMembers như trước
            const string sql = @"
SELECT
    (SELECT COUNT(1) FROM dbo.Contracts WHERE MainTenantId=@id)
  + (SELECT COUNT(1) FROM dbo.ContractMembers WHERE TenantId=@id);";

            var c = Convert.ToInt32(Db.ExecuteScalar(sql, Db.P("@id", tenantId)) ?? 0);
            return c > 0;
        }

        private static TenantDto Map(DataRow r)
        {
            return new TenantDto
            {
                TenantId = Convert.ToInt32(r["TenantId"]),
                FullName = Convert.ToString(r["FullName"]) ?? "",
                Gender = r["Gender"] == DBNull.Value ? null : Convert.ToString(r["Gender"]),
                DOB = r["DOB"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(r["DOB"]),
                IdNumber = r["IdNumber"] == DBNull.Value ? null : Convert.ToString(r["IdNumber"]),
                Phone = r["Phone"] == DBNull.Value ? null : Convert.ToString(r["Phone"]),
                Email = r["Email"] == DBNull.Value ? null : Convert.ToString(r["Email"]),
                Hometown = r["Hometown"] == DBNull.Value ? null : Convert.ToString(r["Hometown"]),
                Note = r["Note"] == DBNull.Value ? null : Convert.ToString(r["Note"]),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }
    }
}
