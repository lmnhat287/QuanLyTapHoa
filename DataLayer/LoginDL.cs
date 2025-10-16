using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TransferObject;

namespace DataLayer
{
    public class LoginDL:DataProvider
    {
        public bool CheckLogin(string username, string password)
        {
            string sql = "SELECT COUNT(*) FROM USERS WHERE Username=@user AND Password=@pass";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@user", username),
                new SqliteParameter("@pass", password)
            };

            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return Convert.ToInt32(result) > 0;
        }
    }
}