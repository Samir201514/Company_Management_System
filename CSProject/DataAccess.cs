using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CSProject
{
    /// <summary>
    /// Thin ADO.NET helper. Every call opens its own short-lived connection (ADO.NET pools them),
    /// so nothing is leaked and nothing stays open for the lifetime of a form.
    /// All methods accept SqlParameters - never concatenate user input into SQL.
    /// </summary>
    public class DataAccess
    {
        private static string connectionString;

        private static string ConnectionString
        {
            get { return connectionString ?? (connectionString = LoadConnectionString()); }
        }

        private static string LoadConnectionString()
        {
            var cs = ConfigurationManager.ConnectionStrings["OfficeDb"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                throw new ConfigurationErrorsException("Connection string 'OfficeDb' is missing from App.config.");
            return cs.ConnectionString;
        }

        public DataTable ExecuteQueryTable(string sql, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            using (var sda = new SqlDataAdapter(cmd))
            {
                AddParameters(cmd, parameters);
                var dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public DataSet ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            using (var sda = new SqlDataAdapter(cmd))
            {
                AddParameters(cmd, parameters);
                var ds = new DataSet();
                sda.Fill(ds);
                return ds;
            }
        }

        public int ExecuteDMLQuery(string sql, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, parameters);
                con.Open();
                var result = cmd.ExecuteScalar();
                return result == DBNull.Value ? null : result;
            }
        }

        /// <summary>Convenience: wraps user text for a LIKE '%text%' search (escapes % _ [ ).</summary>
        public static string Like(string text)
        {
            text = (text ?? "").Trim()
                .Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return "%" + text + "%";
        }

        /// <summary>Next id such as HR-004 / D-002 / T-010, based on the highest numeric suffix (not string order).</summary>
        public string NextId(string table, string column, string prefix)
        {
            var dt = ExecuteQueryTable(
                "SELECT " + column + " FROM " + table + " WHERE " + column + " LIKE @p",
                new SqlParameter("@p", prefix + "-%"));

            int max = 0;
            foreach (DataRow row in dt.Rows)
            {
                var parts = row[0].ToString().Split('-');
                int n;
                if (parts.Length == 2 && int.TryParse(parts[1], out n) && n > max)
                    max = n;
            }
            return prefix + "-" + (max + 1).ToString("d3");
        }

        public static SqlParameter Money(string name, decimal value)
        {
            return new SqlParameter(name, SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = Math.Round(value, 2) };
        }

        public static SqlParameter DateOnly(string name, DateTime value)
        {
            return new SqlParameter(name, SqlDbType.Date) { Value = value.Date };
        }

        private static void AddParameters(SqlCommand cmd, SqlParameter[] parameters)
        {
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
        }
    }
}
