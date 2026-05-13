using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CompanySystem.DAL
{
    internal class DataAccessLayer
    {
        SqlConnection conn;

        public DataAccessLayer()
        {
            conn = new SqlConnection(@"Data Source=DESKTOP-M82BH8U\SQLEXPRESS;Initial Catalog=scott;Integrated Security=True");
        }

        private void OpenConnection()
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();
        }

        private void CloseConnection()
        {
            if (conn.State == ConnectionState.Open)
                conn.Close();
        }

        public DataTable GetData(string procName, SqlParameter[] parameters)
        {
            OpenConnection();
            SqlCommand cmd = new SqlCommand(procName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            CloseConnection();
            return dt;
        }

        public void ExecuteCommand(string procName, SqlParameter[] parameters)
        {
            OpenConnection();
            SqlCommand cmd = new SqlCommand(procName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            cmd.ExecuteNonQuery();
            CloseConnection();
        }
    }
}
