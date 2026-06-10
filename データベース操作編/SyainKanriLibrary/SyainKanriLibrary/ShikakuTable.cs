using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyainKanriLibrary
{
    public class ShikakuTable
    {
        public int Insert(Shikaku shikaku)
        {
            int ret = 0;
            
            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "INSERT INTO shikaku (shikakuno, shikakuname, teate) VALUES (@shikakuno, @shikakuname, @teate)";
                SqlCommand command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("@shikakuno", shikaku.ShikakuNo);
                command.Parameters.AddWithValue("@shikakuname",shikaku.ShikakuName);
                command.Parameters.AddWithValue("@teate",shikaku.Teate);

                connection.Open();
                ret = command.ExecuteNonQuery();
            }
            return ret;
        }

        public Shikaku GetShikakuByShikakuNo(int shikakuNo)
        {
            Shikaku shikaku = null;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM shikaku WHERE shikakuno = @shikakuno";
                SqlDataAdapter adapter = new SqlDataAdapter(sql,connection);

                adapter.SelectCommand.Parameters.AddWithValue("@shikakuno", shikakuNo);

                DataTable table = new DataTable();

                int cnt = adapter.Fill(table);
                if(cnt != 0)
                {
                    shikaku = new Shikaku();

                    shikaku.ShikakuNo = (int)table.Rows[0]["shikakuno"];
                    shikaku.ShikakuName = table.Rows[0]["shikakuname"].ToString();
                    shikaku.Teate = (int)table.Rows[0]["teate"];
                }
            }
            return shikaku;
        }
        public int UpdateShikaku(int shikakuNo, int teate)
        {
            int ret = 0;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using( SqlConnection connection = new SqlConnection( connectionString))
            {
                string sql = "UPDATE shikaku SET teate = @teate WHERE shikakuno = @shikakuno";
                SqlCommand command = new SqlCommand(sql,connection);

                command.Parameters.AddWithValue("teate", teate);
                command.Parameters.AddWithValue("shikakuno", shikakuNo);

                connection.Open();
                ret = command.ExecuteNonQuery();
            }

            return ret;
        }

        public DataTable GetShikaku()
        {
            DataTable table = new DataTable();

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM shikaku";
                SqlDataAdapter adapter = new SqlDataAdapter(sql,connection);

                adapter.Fill(table);
            }
            return table;
        }
    }
}
