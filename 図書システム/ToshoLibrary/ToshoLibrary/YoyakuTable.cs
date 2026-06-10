using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ToshoLibrary
{
    public class YoyakuTable
    {
        public int Insert(Yoyaku yoyaku)
        {
            int ret = 0;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "INSERT INTO yoyaku (isbn, gakuno, yoyakudate) VALUES (@isbn, @gakuno, GETDATE())";
                SqlCommand command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("@isbn", yoyaku.Isbn);
                command.Parameters.AddWithValue("@gakuno", yoyaku.GakuNo);

                connection.Open();
                ret = command.ExecuteNonQuery();
            }
            return ret;
        }

        public Yoyaku GetYoyakuByIsbn(String isbn)
        {
            Yoyaku yoyaku = null;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM yoyaku INNER JOIN BOOK ON yoyaku.isbn = book.isbn INNER JOIN gakusei ON yoyaku.gakuno = Gakusei.gakuno WHERE yoyaku.isbn = @isbn";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@isbn", isbn);
                DataTable table = new DataTable();
                int ret = adapter.Fill(table);

                if(ret != 0)
                {
                    yoyaku = new Yoyaku();
                    yoyaku.GakuNo = table.Rows[0]["gakuno"].ToString();
                    yoyaku.GakuName = table.Rows[0]["gakuname"].ToString();
                    yoyaku.Title = table.Rows[0]["Title"].ToString();
                    yoyaku.MailAddress = table.Rows[0]["mailaddress"].ToString();
                }
            }
            return yoyaku;
        }

        public bool IsYoyaku(string isbn, string gakuNo)
        {
            bool ret = false;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM yoyaku WHERE isbn = @isbn AND gakuno = @gakuno";
                SqlDataAdapter adapter = new SqlDataAdapter( sql, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@isbn", isbn);
                adapter.SelectCommand.Parameters.AddWithValue("@gakuno", gakuNo);

                DataTable table = new DataTable();
                int retCheck = adapter.Fill(table);
                if(retCheck != 0)
                {
                    ret = true;
                }
            }
            return ret;
        }

        public int Delete(string isbn, string gakuNo)
        {
            int ret = 0;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "DELETE FROM yoyaku WHERE isbn = @isbn AND gakuno = @gakuno";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@isbn", isbn);
                command.Parameters.AddWithValue("@gakuno", gakuNo);

                connection.Open();
                ret = command.ExecuteNonQuery();
            }
            return ret;
        }

        public DataTable GetYoyakuByGakuNo(string gakuNo)
        {
            DataTable dataTable = new DataTable();

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM yoyaku INNER JOIN book on yoyaku.isbn = book.isbn WHERE gakuno = @gakuno";
                SqlDataAdapter adapter = new SqlDataAdapter(sql,connection);
                adapter.SelectCommand.Parameters.AddWithValue("@gakuno", gakuNo);
                adapter.Fill(dataTable);
            }
            return dataTable;
        }
    }
}
