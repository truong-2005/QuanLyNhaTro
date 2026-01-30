using System;
using System.Collections.Generic;
using System.Data;
using PhanMemQuanLyNhaTro.UI.Utils;

namespace PhanMemQuanLyNhaTro.DAL.Repositories
{
    public class UserRepository
    {
        public bool ExistsUsername(string username)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.Users WHERE Username=@u;";
            var c = Convert.ToInt32(Db.ExecuteScalar(sql, Db.P("@u", username)) ?? 0);
            return c > 0;
        }

        // Insert đúng schema: PasswordSalt VARBINARY(16), PasswordHash VARBINARY(32), RoleId INT
        public int Insert(string username, byte[] passwordSalt, byte[] passwordHash, string? fullName, int roleId)
        {
            const string sql = @"
INSERT INTO dbo.Users(Username, PasswordSalt, PasswordHash, FullName, RoleId, IsActive)
VALUES (@u, @salt, @hash, @fn, @rid, 1);
SELECT SCOPE_IDENTITY();";

            var idObj = Db.ExecuteScalar(sql,
                Db.P("@u", username),
                Db.P("@salt", passwordSalt),
                Db.P("@hash", passwordHash),
                Db.P("@fn", fullName),
                Db.P("@rid", roleId)
            );

            return Convert.ToInt32(idObj);
        }

        // Lấy dữ liệu auth theo username
        public (int UserId, string Username, byte[] Salt, byte[] Hash, string? FullName, int RoleId, bool IsActive)? GetAuthByUsername(string username)
        {
            const string sql = @"
SELECT TOP 1 UserId, Username, PasswordSalt, PasswordHash, FullName, RoleId, IsActive
FROM dbo.Users
WHERE Username=@u;";

            var dt = Db.Query(sql, Db.P("@u", username));
            if (dt.Rows.Count == 0) return null;

            var r = dt.Rows[0];

            return (
                Convert.ToInt32(r["UserId"]),
                Convert.ToString(r["Username"]) ?? "",
                (byte[])r["PasswordSalt"],
                (byte[])r["PasswordHash"],
                r["FullName"] == DBNull.Value ? null : Convert.ToString(r["FullName"]),
                Convert.ToInt32(r["RoleId"]),
                Convert.ToBoolean(r["IsActive"])
            );
        }
    }
}
