using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ToshoLibrary
{
    public class GakuseiTable
    {
        public Gakusei GetGakuseiByGakuNo(string gakuNo)
        {
            Gakusei gakusei = null;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM gakusei WHERE gakuno = @gakuNo";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);

                adapter.SelectCommand.Parameters.AddWithValue("@gakuNo", gakuNo);
                DataTable table = new DataTable();
                int ret = adapter.Fill(table);

                if(ret != 0)
                {
                    gakusei = new Gakusei();
                    gakusei.GakuNo = table.Rows[0]["gakuno"].ToString();
                    gakusei.GakuName = table.Rows[0]["gakuname"].ToString();
                    gakusei.MailAddress = table.Rows[0]["mailaddress"].ToString();
                    gakusei.Zaiseki = (bool)table.Rows[0]["zaiseki"];

                }
                return gakusei;
            }
        }
    }
}
