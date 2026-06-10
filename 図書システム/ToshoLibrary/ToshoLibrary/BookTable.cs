using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToshoLibrary
{
    public class BookTable
    {
        public Book GetBookByIsbn(string isbn)
        {
            Book book = null;

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM book WHERE isbn = @isbn";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);

                adapter.SelectCommand.Parameters.AddWithValue("isbn", isbn);
                DataTable table = new DataTable();

                int ret = adapter.Fill(table);
                if(ret != 0)
                {
                    book = new Book();
                    book.Isbn = table.Rows[0]["isbn"].ToString();
                    book.Title = table.Rows[0]["title"].ToString();
                    book.Writer = table.Rows[0]["writer"].ToString();
                    book.Publisher = table.Rows[0]["publisher"].ToString();
                }
                return book;
            }
        }

        public DataTable GetBookByTitle(string title)
        {

            DataTable table = new DataTable();

            string connectionString = Properties.Settings.Default.DBConnectionString;
            using( SqlConnection connection = new SqlConnection(connectionString))
            {

                string sql = "SELECT * FROM book WHERE title LIKE @title";
                SqlDataAdapter adapter = new SqlDataAdapter( sql, connection);

                adapter.SelectCommand.Parameters.AddWithValue("@title", "%" + title + "%");
                adapter.Fill(table);
            }
            return table;
        }
    }
}
