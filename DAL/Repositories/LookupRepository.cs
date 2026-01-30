using System.Data;
using PhanMemQuanLyNhaTro.DTO;
using PhanMemQuanLyNhaTro.UI.Utils;

namespace PhanMemQuanLyNhaTro.DAL.Repositories
{
    public class LookupRepository
    {
        public List<LookupItemDto> GetRooms()
        {
            const string sql = @"SELECT RoomId, BuildingId, RoomCode FROM dbo.Rooms ORDER BY BuildingId, RoomCode;";
            var dt = Db.Query(sql);
            var list = new List<LookupItemDto>();
            foreach (DataRow r in dt.Rows)
            {
                int id = Convert.ToInt32(r["RoomId"]);
                int b = Convert.ToInt32(r["BuildingId"]);
                string code = Convert.ToString(r["RoomCode"]) ?? "";
                list.Add(new LookupItemDto { Id = id, Text = $"B{b} - {code} (RoomId={id})" });
            }
            return list;
        }

        public List<LookupItemDto> GetTenants()
        {
            const string sql = @"SELECT TenantId, FullName, Phone, IdNumber FROM dbo.Tenants ORDER BY FullName;";
            var dt = Db.Query(sql);
            var list = new List<LookupItemDto>();
            foreach (DataRow r in dt.Rows)
            {
                int id = Convert.ToInt32(r["TenantId"]);
                string name = Convert.ToString(r["FullName"]) ?? "";
                string phone = r["Phone"] == DBNull.Value ? "" : Convert.ToString(r["Phone"]) ?? "";
                string cccd = r["IdNumber"] == DBNull.Value ? "" : Convert.ToString(r["IdNumber"]) ?? "";
                var extra = $"{(phone.Length > 0 ? phone : "")}{(cccd.Length > 0 ? $" - {cccd}" : "")}".Trim();
                list.Add(new LookupItemDto { Id = id, Text = extra.Length > 0 ? $"{name} ({extra})" : name });
            }
            return list;
        }

        public List<LookupItemDto> GetMeterServices()
        {
            const string sql = @"
SELECT ServiceId, ServiceName, Unit
FROM dbo.Services
WHERE ServiceType=N'Meter' AND IsActive=1
ORDER BY ServiceName;";
            var dt = Db.Query(sql);
            var list = new List<LookupItemDto>();
            foreach (DataRow r in dt.Rows)
            {
                int id = Convert.ToInt32(r["ServiceId"]);
                string name = Convert.ToString(r["ServiceName"]) ?? "";
                string unit = Convert.ToString(r["Unit"]) ?? "";
                list.Add(new LookupItemDto { Id = id, Text = $"{name} ({unit})" });
            }
            return list;
        }
    }
}
