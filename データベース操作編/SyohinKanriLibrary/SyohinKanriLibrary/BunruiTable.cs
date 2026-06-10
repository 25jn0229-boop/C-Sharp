using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyohinKanriLibrary
{
    public class BunruiTable
    {
        //P.42のコード
        //商品分類テーブルからすべてのレコードを取得して返却するメソッド
       
        public DataTable GetBunrui()
        {
            DataTable table = new DataTable();
            string connectionString = Properties.Settings.Default.DBConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM bunrui";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                adapter.Fill(table);
            }
            return table;
        }
    }
}
