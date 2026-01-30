using System;
using System.Collections.Generic;
using System.Data;
using PhanMemQuanLyNhaTro.DTO;
using PhanMemQuanLyNhaTro.UI.Utils;

namespace PhanMemQuanLyNhaTro.DAL.Repositories
{
    public class AuditLogRepository
    {
        public void Insert(AuditLogDto log)
        {
            const string sql = @"
INSERT INTO AuditLogs(Action, Entity, EntityId, Detail, CreatedAt, UserId)
VALUES (@a, @e, @eid, @d, GETDATE(), @uid);";

            Db.ExecuteNonQuery(sql,
                Db.P("@a", log.Action),
                Db.P("@e", log.Entity),
                Db.P("@eid", log.EntityId),
                Db.P("@d", log.Detail),
                Db.P("@uid", log.UserId)
            );
        }

        public List<AuditLogDto> GetRecent(int top = 50)
        {
            var sql = $@"
SELECT TOP ({top})
    AuditLogId, Action, Entity, EntityId, Detail, CreatedAt, UserId
FROM AuditLogs
ORDER BY CreatedAt DESC;";

            var dt = Db.Query(sql);

            var list = new List<AuditLogDto>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new AuditLogDto
                {
                    AuditLogId = Convert.ToInt32(r["AuditLogId"]),
                    Action = Convert.ToString(r["Action"]) ?? "",
                    Entity = Convert.ToString(r["Entity"]) ?? "",
                    EntityId = r["EntityId"] == DBNull.Value ? 0 : Convert.ToInt32(r["EntityId"]),
                    Detail = r["Detail"] as string,
                    CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                    UserId = r["UserId"] == DBNull.Value ? 0 : Convert.ToInt32(r["UserId"]),
                });
            }
            return list;
        }
    }
}
