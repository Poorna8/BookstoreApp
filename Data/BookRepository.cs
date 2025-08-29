using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BookstoreApp.Models;
using Microsoft.Data.SqlClient;

namespace BookstoreApp.Data
{
    public class BookRepository
    {
        private readonly string connectionString ="Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BookstoreDB;Integrated Security=True;Persist Security Info=False;Pooling=False;Multiple Active Result Sets=False;Encrypt=True;Trust Server Certificate=True;Command Timeout=0";

        // CREATE
        public void AddBook(Book book)
        {
            string query = "INSERT INTO Books (Title, Author, Price) VALUES (@Title, @Author, @Price)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Title", book.Title);
                cmd.Parameters.AddWithValue("@Author", book.Author);
                cmd.Parameters.AddWithValue("@Price", book.Price);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        // READ ALL (SqlDataReader)
        public List<Book> GetBooks()
        {
            List<Book> books = new List<Book>();
            string query = "SELECT * FROM Books";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    books.Add(new Book
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        Author = reader["Author"].ToString(),
                        Price = Convert.ToDecimal(reader["Price"])
                    });
                }
                connection.Close();
            }
            return books;
        }

        // UPDATE
        public bool UpdateBook(Book book)
        {
            string query = "UPDATE Books SET Title = @Title, Author = @Author, Price = @Price WHERE BookId = @BookId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Title", book.Title);
                cmd.Parameters.AddWithValue("@Author", book.Author);
                cmd.Parameters.AddWithValue("@Price", book.Price);
                cmd.Parameters.AddWithValue("@BookId", book.Id);

                connection.Open();
                int rows = cmd.ExecuteNonQuery();
                connection.Close();

                return rows > 0;
            }
        }

        // DELETE
        public bool DeleteBook(int bookId)
        {
            string query = "DELETE FROM Books WHERE BookId = @BookId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Id", bookId);

                connection.Open();
                int rows = cmd.ExecuteNonQuery();
                connection.Close();

                return rows > 0;
            }
        }

        // READ WITH DataSet (Disconnected)
        public DataTable GetBooksDataSet()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Books", connection);
                DataSet ds = new DataSet();
                adapter.Fill(ds, "Books");
                return ds.Tables["Books"];
            }
        }

        // CALL STORED PROCEDURE (Optional Enhancement)
        public void AddBookWithSP(Book book)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("AddBook", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Title", book.Title);
                cmd.Parameters.AddWithValue("@Author", book.Author);
                cmd.Parameters.AddWithValue("@Price", book.Price);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }
    }
}
