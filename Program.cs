using System;
using System.Data;
using System.Data.SqlClient;

using BookstoreApp.Models;
using Microsoft.Data.SqlClient;

namespace BookstoreApp
{
    class Program
    {
        static string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BookstoreDB;Integrated Security=True;Persist Security Info=False;Pooling=False;Multiple Active Result Sets=False;Encrypt=True;Trust Server Certificate=True;Command Timeout=0";

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=== Bookstore Management ===");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. View Books");
                Console.WriteLine("3. Update Book");
                Console.WriteLine("4. Delete Book");
                Console.WriteLine("5. View Books (DataSet)");
                Console.WriteLine("0. Exit");
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddBook(); break;
                    case "2": ViewBooks(); break;
                    case "3": UpdateBook(); break;
                    case "4": DeleteBook(); break;
                    case "5": ViewBooksDataSet(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice"); break;
                }
            }
        }

        // CREATE
        static void AddBook()
        {
            Console.Write("Enter Title: ");
            string Title = Console.ReadLine();
            Console.Write("Enter Author: ");
            string Author = Console.ReadLine();
            Console.Write("Enter Price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            string query = "INSERT INTO Books (Title, Author, Price) VALUES (@Title, @Author, @Price)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Title", Title);
                cmd.Parameters.AddWithValue("@Author", Author);
                cmd.Parameters.AddWithValue("@Price", price);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
            }
            Console.WriteLine("Book added successfully.");
        }

        // READ
        static void ViewBooks()
        {
            string query = "SELECT * FROM Books";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Console.WriteLine("\n--- Book List ---");
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["Id"]}, Title: {reader["Title"]}, Author: {reader["Author"]}, Price: {reader["Price"]}");
                }
                connection.Close();
            }
        }

        // UPDATE
        static void UpdateBook()
        {
            Console.Write("Enter BookId to Update: ");
            int bookId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter New Title: ");
            string title = Console.ReadLine();
            Console.Write("Enter New Author: ");
            string author = Console.ReadLine();
            Console.Write("Enter New Price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            string query = "UPDATE Books SET Title = @Title, Author = @Author, Price = @Price WHERE BookId = @BookId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Author", author);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@BookId", bookId);

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                connection.Close();

                Console.WriteLine(rowsAffected > 0 ? "Book updated successfully." : "Book not found.");
            }
        }

        // DELETE
        static void DeleteBook()
        {
            Console.Write("Enter BookId to Delete: ");
            int bookId = Convert.ToInt32(Console.ReadLine());

            string query = "DELETE FROM Books WHERE BookId = @BookId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@BookId", bookId);

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                connection.Close();

                Console.WriteLine(rowsAffected > 0 ? "Book deleted successfully." : "Book not found.");
            }
        }

        // READ with DataSet (Disconnected mode)
        static void ViewBooksDataSet()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Books", connection);
                DataSet ds = new DataSet();
                adapter.Fill(ds, "Books");

                Console.WriteLine("\n--- Book List (DataSet) ---");
                foreach (DataRow row in ds.Tables["Books"].Rows)
                {
                    Console.WriteLine($"ID: {row["Id"]}, Title: {row["Title"]}, Author: {row["Author"]}, Price: {row["Price"]}");
                }
            }
        }
    }
}
