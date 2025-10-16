using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

namespace DataLayer
{
    public class DataProvider
    {
        private SqliteConnection cn;
        public DataProvider()
        {
            string cnStr = "Data Source=E:/DoAn/QuanLyTapHoa/QuanLyTapHoa/QuanLyTapHoa.db;";
            cn = new SqliteConnection(cnStr);
        }
        public void Connect()
        {
            try
            {
                if (cn != null && cn.State == ConnectionState.Closed)
                {
                    cn.Open();
                }
            }
            catch (SqliteException ex)
            {
                Console.WriteLine("Lỗi kết nối cơ sở dữ liệu: " + ex.Message);
            }
        }

        public void Disconnect()
        {
            try
            {
                if (cn != null && cn.State == ConnectionState.Open)
                {
                    cn.Close();
                }
            }
            catch (SqliteException ex)
            {
                Console.WriteLine("Lỗi ngắt kết nối cơ sở dữ liệu: " + ex.Message);
            }
        }

        public object MyExecuteScalar(string sql, CommandType type)
        {
            try
            {
                Connect();
                using (var cmd = new SqliteCommand(sql, cn))
                {
                    // SQLite không hỗ trợ CommandType.StoredProcedure
                    return cmd.ExecuteScalar();
                }
            }
            catch (SqliteException ex)
            {
                throw ex;
            }
            finally
            {
                Disconnect();
            }
        }

        public object MyExecuteScalar(string sql, CommandType type, List<SqliteParameter> parameters)
        {
            try
            {
                Connect();
                using (var cmd = new SqliteCommand(sql, cn))
                {
                    if (parameters != null)
                    {
                        foreach (var parameter in parameters)
                        {
                            cmd.Parameters.Add(parameter);
                        }
                    }
                    return cmd.ExecuteScalar();
                }
            }
            catch (SqliteException ex)
            {
                throw ex;
            }
            finally
            {
                Disconnect();
            }
        }

        public SqliteDataReader MyExecuteReader(string sql, CommandType type)
        {
            try
            {
                Connect();
                var cmd = new SqliteCommand(sql, cn);
                return cmd.ExecuteReader();
            }
            catch (SqliteException ex)
            {
                throw ex;
            }
        }

        public int MyExecuteNonQuery(string sql, CommandType type, List<SqliteParameter> parameters)
        {
            try
            {
                Connect();
                using (var cmd = new SqliteCommand(sql, cn))
                {
                    if (parameters != null)
                    {
                        foreach (var parameter in parameters)
                        {
                            cmd.Parameters.Add(parameter);
                        }
                    }
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (SqliteException ex)
            {
                throw ex;
            }
            finally
            {
                Disconnect();
            }
        }

        public DataTable MyExecuteQuery(string sql, CommandType type, List<SqliteParameter> parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                Connect();
                using (var cmd = new SqliteCommand(sql, cn))
                {
                    if (parameters != null)
                    {
                        foreach (var parameter in parameters)
                        {
                            cmd.Parameters.Add(parameter);
                        }
                    }
                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw ex;
            }
            finally
            {
                Disconnect();
            }
            return dt;
        }

    }
}
