using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;
using TransferObject;

namespace DataLayer
{
    public class ChangePW_DL: DataProvider
    {
        public bool CheckOldPassword(string username, string oldPassword)
        {
            string sql = "SELECT COUNT(*) FROM USERS WHERE Username=@user AND Password=@oldpass";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@user", username),
                new SqliteParameter("@oldpass", oldPassword)
            };

            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return Convert.ToInt32(result) > 0;
        }

        public bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            string sql = "UPDATE USERS SET Password=@newpass WHERE Username=@user AND Password=@oldpass";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@newpass", newPassword),
                new SqliteParameter("@user", username),
                new SqliteParameter("@oldpass", oldPassword)
            };

            int rows = MyExecuteNonQuery(sql, CommandType.Text, parameters);
            return rows > 0;
        }
    }
}
