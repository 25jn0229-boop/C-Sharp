using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Diagnostics.Contracts;
using System.Runtime.Remoting.Messaging;

namespace SyohinKanriLibrary
{
    public class SyohinTable
    {
        //P.13のコード
        //商品テーブルの全てのレコードを返却するメソッド
        public DataTable GetSyohin()
        {
            DataTable table = new DataTable();
            string connectionString = Properties.Settings.Default.DBConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM syohin";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                adapter.Fill(table);
            }
            return table;
        }
        //P.18のコード
        //商品テーブルを商品コードを条件に選択して返却するメソッド
        public Syohin GetSyohinSyohinCode(string syohinCode)
        {
            Syohin syohin = null;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = @"SELECT syohin.*,bunruiname 
　　　　　　　　　　　　　　　 FROM syohin
                               INNER JOIN bunrui 
                               ON syohin.bunruino = bunrui.bunruino
                               wHERE syohincode = @syohincode";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@syohincode", syohinCode);
                DataTable table = new DataTable();
                int cnt = adapter.Fill(table);

                if (cnt != 0)
                {
                    syohin = new Syohin();
                    syohin.SyohinCode = table.Rows[0]["syohincode"].ToString();
                    syohin.SyohinName = table.Rows[0]["syohinname"].ToString();
                    syohin.Price = (int)table.Rows[0]["price"];
                    syohin.BunruiNo = (int)table.Rows[0]["bunruino"];
                    syohin.BunruiName = table.Rows[0]["bunruiname"].ToString();
                }
            }
            return syohin;
        }
        //P.22のコードを全て入力してビルドを行う
        //商品テーブルの商品名を条件にレコードを選択して返却するメソッド
        public DataTable GetSyohinBySyohinName(string syohinName)
        {
            DataTable table = new DataTable();

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection( connectionString))
            {
                string sql = "SELECT SyohinCode, SyohinName, Price, Bunrui.BunruiName FROM Syohin INNER JOIN Bunrui ON Syohin.BunruiNo = Bunrui.BunruiNo WHERE SyohinName LIKE @syohinName";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                
                adapter.SelectCommand.Parameters.AddWithValue("@syohinName", "%" + syohinName + "%");
                adapter.Fill(table);

            }
            return table;
        }


        //P.41～42のコード
        //syohinテーブルにレコードを追加するメソッド
        public int InsertSyohin(Syohin syohin)
        {
            int ret = 0;
            string connectionString = Properties.Settings.Default.DBConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = @"INSERT INTO syohin(syohincode,syohinname,price,bunruino)
                               VALUES(@syohincode,@syohinname,@price,@bunruino)";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@syohincode", syohin.SyohinCode);
                command.Parameters.AddWithValue("@syohinname", syohin.SyohinName);
                command.Parameters.AddWithValue("@price", syohin.Price);
                command.Parameters.AddWithValue("@bunruino", syohin.BunruiNo);
                connection.Open();
                ret = command.ExecuteNonQuery();
            }
            return ret;
        }
        //P.48～49のコード
        //商品テーブルを商品コードを条件に選択し、返却するメソッド
        public Syohin GetSyohinBySyohinCode(string syohinCode)
        {
            Syohin syohin = null;
            string connectionString = Properties.Settings.Default.DBConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = @"SELECT syohin.*,bunruiname
                                FROM syohin
                                INNER JOIN bunrui
                                ON syohin.bunruino = bunrui.bunruino
                                WHERE syohincode = @syohincode";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@syohincode", syohinCode);

                DataTable table = new DataTable();
                int cnt = adapter.Fill(table);
                if (cnt != 0)
                {

                    syohin = new Syohin();
                    syohin.SyohinCode = table.Rows[0]["syohincode"].ToString();
                    syohin.SyohinName = table.Rows[0]["syohinname"].ToString();
                    syohin.Price = (int)table.Rows[0]["price"];
                    syohin.BunruiNo = (int)table.Rows[0]["bunruino"];
                    syohin.BunruiName = table.Rows[0]["bunruiname"].ToString();
                }
            }
            return syohin;
        }
        //P.49のコード
        //商品テーブルの商品コードを条件に価格を変更するメソッド
        public int UpdateSyohin(string syohinCode, int price)
        {
            int ret = 0;
            string connectionString = Properties.Settings.Default.DBConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = @"UPDATE syohin
                             SET price = @price
                             WHERE syohincode = @syohincode";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@price", price);
                command.Parameters.AddWithValue("@syohincode", syohinCode);
                connection.Open();
                ret = command.ExecuteNonQuery(); 
            }
            return ret;
        }
        //P.54のコード31～46行目のコードを全て入力してビルドを行う
        //商品テーブルの商品コードを条件にレコードを削除するメソッド
        public int DeleteSyohin(string syohinCode)
        {
            int ret = 0;
            string connectionString = Properties.Settings.Default.DBConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = @"DELETE FROM syohin
                                WHERE syohincode = @syohincode";
                SqlCommand command = new SqlCommand(sql,connection);
                command.Parameters.AddWithValue("@syohincode", syohinCode);
                connection.Open();
                ret = command.ExecuteNonQuery();
            }
            return ret;

        }
    }
}
