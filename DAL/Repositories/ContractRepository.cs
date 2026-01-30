using System.Data;
using Microsoft.Data.SqlClient;
using PhanMemQuanLyNhaTro.DTO;
using PhanMemQuanLyNhaTro.UI.Utils;

namespace PhanMemQuanLyNhaTro.DAL.Repositories
{
    public class ContractRepository
    {
        public List<ContractViewDto> ListView(string? keyword = null, string? status = null)
        {
            var sql = @"
SELECT
    c.ContractId, c.RoomId, r.RoomCode,
    c.MainTenantId, t.FullName AS MainTenantName,
    c.ContractCode, c.StartDate, c.EndDate,
    c.Deposit, c.RentPrice, c.PayDay, c.Status, c.CreatedBy, c.CreatedAt, c.Note
FROM dbo.Contracts c
JOIN dbo.Rooms r ON r.RoomId = c.RoomId
JOIN dbo.Tenants t ON t.TenantId = c.MainTenantId
WHERE 1=1
";
            var ps = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND (c.ContractCode LIKE @kw OR r.RoomCode LIKE @kw OR t.FullName LIKE @kw) ";
                ps.Add(Db.P("@kw", $"%{keyword.Trim()}%"));
            }

            if (!string.IsNullOrWhiteSpace(status) && status != "All")
            {
                sql += " AND c.Status = @st ";
                ps.Add(Db.P("@st", status));
            }

            sql += " ORDER BY c.CreatedAt DESC;";

            var dt = Db.Query(sql, ps.ToArray());
            var list = new List<ContractViewDto>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new ContractViewDto
                {
                    ContractId = Convert.ToInt32(r["ContractId"]),
                    RoomId = Convert.ToInt32(r["RoomId"]),
                    RoomCode = Convert.ToString(r["RoomCode"]) ?? "",
                    MainTenantId = Convert.ToInt32(r["MainTenantId"]),
                    MainTenantName = Convert.ToString(r["MainTenantName"]) ?? "",
                    ContractCode = Convert.ToString(r["ContractCode"]) ?? "",
                    StartDate = Convert.ToDateTime(r["StartDate"]),
                    EndDate = r["EndDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(r["EndDate"]),
                    Deposit = Convert.ToDecimal(r["Deposit"]),
                    RentPrice = Convert.ToDecimal(r["RentPrice"]),
                    PayDay = Convert.ToByte(r["PayDay"]),
                    Status = Convert.ToString(r["Status"]) ?? "Active",
                    CreatedBy = r["CreatedBy"] == DBNull.Value ? null : (int?)Convert.ToInt32(r["CreatedBy"]),
                    CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                    Note = r["Note"] == DBNull.Value ? null : Convert.ToString(r["Note"])
                });
            }
            return list;
        }

        public bool ContractCodeExists(string code, int? excludeId = null)
        {
            var sql = "SELECT COUNT(1) FROM dbo.Contracts WHERE ContractCode=@code";
            var ps = new List<SqlParameter> { Db.P("@code", code.Trim()) };
            if (excludeId.HasValue)
            {
                sql += " AND ContractId <> @id";
                ps.Add(Db.P("@id", excludeId.Value));
            }
            var c = Convert.ToInt32(Db.ExecuteScalar(sql, ps.ToArray()) ?? 0);
            return c > 0;
        }

        public bool HasActiveContract(int roomId, int? excludeContractId = null)
        {
            var sql = "SELECT COUNT(1) FROM dbo.Contracts WHERE RoomId=@rid AND Status=N'Active'";
            var ps = new List<SqlParameter> { Db.P("@rid", roomId) };
            if (excludeContractId.HasValue)
            {
                sql += " AND ContractId <> @cid";
                ps.Add(Db.P("@cid", excludeContractId.Value));
            }
            var c = Convert.ToInt32(Db.ExecuteScalar(sql, ps.ToArray()) ?? 0);
            return c > 0;
        }

        public ContractDto? GetById(int contractId)
        {
            const string sql = @"
SELECT ContractId, RoomId, MainTenantId, ContractCode, StartDate, EndDate, Deposit, RentPrice, PayDay, Status, CreatedBy, CreatedAt, Note
FROM dbo.Contracts WHERE ContractId=@id;";
            var dt = Db.Query(sql, Db.P("@id", contractId));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];

            return new ContractDto
            {
                ContractId = Convert.ToInt32(r["ContractId"]),
                RoomId = Convert.ToInt32(r["RoomId"]),
                MainTenantId = Convert.ToInt32(r["MainTenantId"]),
                ContractCode = Convert.ToString(r["ContractCode"]) ?? "",
                StartDate = Convert.ToDateTime(r["StartDate"]),
                EndDate = r["EndDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(r["EndDate"]),
                Deposit = Convert.ToDecimal(r["Deposit"]),
                RentPrice = Convert.ToDecimal(r["RentPrice"]),
                PayDay = Convert.ToByte(r["PayDay"]),
                Status = Convert.ToString(r["Status"]) ?? "Active",
                CreatedBy = r["CreatedBy"] == DBNull.Value ? null : (int?)Convert.ToInt32(r["CreatedBy"]),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                Note = r["Note"] == DBNull.Value ? null : Convert.ToString(r["Note"])
            };
        }

        public int Insert(ContractDto c)
        {
            const string sql = @"
INSERT INTO dbo.Contracts(RoomId, MainTenantId, ContractCode, StartDate, EndDate, Deposit, RentPrice, PayDay, Status, CreatedBy, Note)
VALUES (@rid, @mid, @code, @sd, @ed, @dep, @rent, @pay, @st, @by, @note);
SELECT SCOPE_IDENTITY();";

            var idObj = Db.ExecuteScalar(sql,
                Db.P("@rid", c.RoomId),
                Db.P("@mid", c.MainTenantId),
                Db.P("@code", c.ContractCode),
                Db.P("@sd", c.StartDate.Date),
                Db.P("@ed", c.EndDate),
                Db.P("@dep", c.Deposit),
                Db.P("@rent", c.RentPrice),
                Db.P("@pay", c.PayDay),
                Db.P("@st", c.Status),
                Db.P("@by", c.CreatedBy),
                Db.P("@note", c.Note)
            );

            var id = Convert.ToInt32(idObj);

            // đảm bảo người đại diện có trong ContractMembers
            EnsureMainMember(id, c.MainTenantId, c.StartDate);

            return id;
        }

        public void Update(ContractDto c)
        {
            const string sql = @"
UPDATE dbo.Contracts
SET RoomId=@rid,
    MainTenantId=@mid,
    ContractCode=@code,
    StartDate=@sd,
    EndDate=@ed,
    Deposit=@dep,
    RentPrice=@rent,
    PayDay=@pay,
    Status=@st,
    Note=@note
WHERE ContractId=@id;";

            Db.ExecuteNonQuery(sql,
                Db.P("@rid", c.RoomId),
                Db.P("@mid", c.MainTenantId),
                Db.P("@code", c.ContractCode),
                Db.P("@sd", c.StartDate.Date),
                Db.P("@ed", c.EndDate),
                Db.P("@dep", c.Deposit),
                Db.P("@rent", c.RentPrice),
                Db.P("@pay", c.PayDay),
                Db.P("@st", c.Status),
                Db.P("@note", c.Note),
                Db.P("@id", c.ContractId)
            );

            EnsureMainMember(c.ContractId, c.MainTenantId, c.StartDate);
        }

        // XÓA CỨNG: xóa members trước rồi xóa contract
        public void DeleteCascade(int contractId)
        {
            using var cn = Db.Open();
            using var tx = cn.BeginTransaction();

            try
            {
                using (var cmd1 = new SqlCommand("DELETE FROM dbo.ContractMembers WHERE ContractId=@id;", cn, tx))
                {
                    cmd1.Parameters.Add(new SqlParameter("@id", contractId));
                    cmd1.ExecuteNonQuery();
                }

                int rows;
                using (var cmd2 = new SqlCommand("DELETE FROM dbo.Contracts WHERE ContractId=@id;", cn, tx))
                {
                    cmd2.Parameters.Add(new SqlParameter("@id", contractId));
                    rows = cmd2.ExecuteNonQuery();
                }

                tx.Commit();

                if (rows == 0) throw new Exception("Không tìm thấy hợp đồng để xóa.");
            }
            catch
            {
                try { tx.Rollback(); } catch { }
                throw;
            }
        }

        private static void EnsureMainMember(int contractId, int mainTenantId, DateTime moveInDate)
        {
            const string sqlCheck = "SELECT COUNT(1) FROM dbo.ContractMembers WHERE ContractId=@cid AND TenantId=@tid;";
            var c = Convert.ToInt32(Db.ExecuteScalar(sqlCheck, Db.P("@cid", contractId), Db.P("@tid", mainTenantId)) ?? 0);
            if (c > 0) return;

            const string sqlIns = @"
INSERT INTO dbo.ContractMembers(ContractId, TenantId, IsMain, MoveInDate, MoveOutDate, Note)
VALUES (@cid, @tid, 1, @in, NULL, NULL);";
            Db.ExecuteNonQuery(sqlIns,
                Db.P("@cid", contractId),
                Db.P("@tid", mainTenantId),
                Db.P("@in", moveInDate.Date)
            );
        }
    }
}
