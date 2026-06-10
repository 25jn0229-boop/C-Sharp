using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyainKanriLibrary
{
    public class SyainTable
    {
        public DataTable GetSyain()
        {
            DataTable table = new DataTable();
            string connectionString = Properties.Settings.Default.DBConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM syain";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                adapter.Fill(table);
            }
            return table;
        }

        public Syain GetSyainBySyainNo(string  syainNo)
        {
            Syain syain = null;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection( connectionString))
            {
                string sql = "SELECT * FROM syain WHERE syainno = @syainno";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);

                adapter.SelectCommand.Parameters.AddWithValue("@syainno", syainNo);

                DataTable table = new DataTable();
                int cnt = adapter.Fill(table); 

                if(cnt != 0)
                {
                    syain = new Syain();

                    syain.SyainNo = table.Rows[0]["syainno"].ToString();
                    syain.SyainName = table.Rows[0]["syainname"].ToString();
                    syain.NyusyaDate = (DateTime)table.Rows[0]["nyusyadate"];
                    syain.Zaisyoku = (bool)table.Rows[0]["zaisyoku"];
                }
            }
            return syain;
        }
    }
}
