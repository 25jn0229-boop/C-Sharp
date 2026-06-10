using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyainKanriLibrary
{
    public  class SyutokuTable
    {
        public int InsertSyutoku(Syutoku syutoku)
        {
            int ret = 0;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "INSERT INTO syutoku (syainno, shikakuno, syutokudate) VALUES(@syainno, @shikakuno, @syutokudate)";
                SqlCommand command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("@syainno",syutoku.SyainNo);
                command.Parameters.AddWithValue("@shikakuno",syutoku.ShikakuNo);
                command.Parameters.AddWithValue("@syutokudate",syutoku.SyutokuDate);

                connection.Open();
                ret = command.ExecuteNonQuery();
            }
            return ret;
        }

        public Syutoku GetSyutoku(Syutoku syutoku)
        {
            Syutoku retSyutoku = null;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM syutoku WHERE syainno = @syainno AND shikakuno = @shikakuno";
                SqlDataAdapter adapter = new SqlDataAdapter(sql,conn);

                adapter.SelectCommand.Parameters.AddWithValue("@syainno", syutoku.SyainNo);
                adapter.SelectCommand.Parameters.AddWithValue("@shikakuno", syutoku.ShikakuNo);

                DataTable table = new DataTable();
                int ret = adapter.Fill(table);
                if(ret != 0)
                {
                    retSyutoku = new Syutoku();

                    retSyutoku.SyainNo = syutoku.SyainNo;
                    retSyutoku.ShikakuNo = syutoku.ShikakuNo;
                    retSyutoku.SyutokuDate = syutoku.SyutokuDate;
                }
            }
            return retSyutoku;
        }
    }
}
