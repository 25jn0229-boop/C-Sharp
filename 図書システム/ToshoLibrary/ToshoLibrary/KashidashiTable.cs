using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToshoLibrary
{
    public class KashidashiTable
    {
        public DataTable GetKashidashiByGakuNo(string gakuNo)
        {
            DataTable table = new DataTable();

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = @"SELECT k.*, b.title 
                       FROM kashidashi k 
                       INNER JOIN book b ON k.isbn = b.isbn 
                       WHERE k.gakuno = @gakuno AND k.hendate IS NULL";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@gakuno", gakuNo);

                adapter.Fill(table);
            }
            return table;
        }

        public bool IsKashidashi(string isbn)
        {
            bool ret = false;
            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection =new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM kashidashi WHERE isbn =@isbn AND hendate IS NULL";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);

                adapter.SelectCommand.Parameters.AddWithValue("@isbn", isbn);
                DataTable table = new DataTable();
                int cnt = adapter.Fill(table);

                if (cnt != 0)
                {
                    ret = true;
                }
            }
            return ret;
        }

        public int Insert(Kashidashi kashidashi)
        {
            int ret = 0;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection( connectionString))
            {
                string sql = "INSERT INTO kashidashi (gakuno, isbn, kashidate, yoteidate) VALUES (@gakuno, @isbn, @kashidate, @yoteidate)";
                SqlCommand command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("@gakuno", kashidashi.GakuNo);
                command.Parameters.AddWithValue("@isbn", kashidashi.Isbn);
                command.Parameters.AddWithValue("@kashidate", kashidashi.KashiDate);
                command.Parameters.AddWithValue("@yoteidate", kashidashi.YoteiDate);

                connection.Open();
                ret = command.ExecuteNonQuery();

            }
            return ret;
        }

        public int Henkyaku(string isbn)
        {
            int ret = 0;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection  connection = new SqlConnection( connectionString))
            {
                string sql = @"UPDATE Kashidashi set hendate = GETDATE() where isbn = @isbn AND HenDate IS NULL;";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@isbn", isbn);
                connection.Open();
                ret = command.ExecuteNonQuery();
            }

            return ret;
        }
    }
}
