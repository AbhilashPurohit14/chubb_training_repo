using System;
using System.Data;
using Microsoft.Data.SqlClient;

class Program
{
    public static void Main(string[] args)
    {
        string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=LibraryPracticeDB;Trusted_Connection=True;Encrypt=False;";
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        Console.WriteLine("Connected to LibraryPracticeDB");

        string query1 = "SELECT Id, Title, Category, AvailableCopies FROM Books";
        using SqlCommand command1 = new SqlCommand(query1, connection);
        using (SqlDataReader reader1 = command1.ExecuteReader())
        {
            while (reader1.Read())
            {
                Console.WriteLine($"{reader1["Id"]} | {reader1["Title"]} | {reader1["Category"]} | Copies: {reader1["AvailableCopies"]}");
            }
        }

        Console.Write("Enter category name: ");
        string cat = Console.ReadLine()!;
        string query2 = "SELECT * FROM Books WHERE Category = @cat";
        using SqlCommand command2 = new SqlCommand(query2, connection);
        command2.Parameters.Add("@cat", SqlDbType.NVarChar, 50).Value = cat;
        using (SqlDataReader reader2 = command2.ExecuteReader())
        {
            if (!reader2.HasRows)
            {
                Console.WriteLine("No books found");
            }
            while (reader2.Read())
            {
                Console.WriteLine($"{reader2["Category"]} - {reader2["Title"]}");
            }
        }

        string query3 = "INSERT INTO Books (Title, Category, AvailableCopies) VALUES (@title, @cat, @copies); SELECT SCOPE_IDENTITY();";
        using SqlCommand command3 = new SqlCommand(query3, connection);
        command3.Parameters.Add("@title", SqlDbType.NVarChar, 100).Value = "Data Structures";
        command3.Parameters.Add("@cat", SqlDbType.NVarChar, 50).Value = "Technology";
        command3.Parameters.Add("@copies", SqlDbType.Int).Value = 5;
        int newId = Convert.ToInt32(command3.ExecuteScalar());
        Console.WriteLine($"Inserted 'Data Structures' with ID: {newId}");

        string query4 = "UPDATE Books SET AvailableCopies = @copies WHERE Id = @id";
        using SqlCommand command4 = new SqlCommand(query4, connection);
        command4.Parameters.Add("@copies", SqlDbType.Int).Value = 7;
        command4.Parameters.Add("@id", SqlDbType.Int).Value = newId;
        int updatedRows = command4.ExecuteNonQuery();
        Console.WriteLine($"Updated rows: {updatedRows}");

        string query5 = "DELETE FROM Books WHERE Id = @id";
        using SqlCommand command5 = new SqlCommand(query5, connection);
        command5.Parameters.Add("@id", SqlDbType.Int).Value = newId;
        int deletedRows = command5.ExecuteNonQuery();
        Console.WriteLine($"Deleted rows: {deletedRows}");

        string query6 = "SELECT COUNT(*) FROM Books";
        using SqlCommand command6 = new SqlCommand(query6, connection);
        int totalBooks = Convert.ToInt32(command6.ExecuteScalar());
        Console.WriteLine($"Total books: {totalBooks}");

        string[] loanCodes = { "L003", "L003" };
        for (int i = 0; i < loanCodes.Length; i++)
        {
            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                string updateQuery = @"UPDATE Books
                                       SET AvailableCopies = AvailableCopies - 1
                                       WHERE Id = @BookId
                                       AND AvailableCopies > 0";

                using SqlCommand updateCommand = new SqlCommand(updateQuery, connection, transaction);
                updateCommand.Parameters.Add("@BookId", SqlDbType.Int).Value = 1;
                int rows = updateCommand.ExecuteNonQuery();
                if (rows == 0)
                {
                    throw new Exception("Book not found or no copies available");
                }
                Console.WriteLine("Available copies reduced");
                string insertQuery = @"INSERT INTO BookLoans
                                       (LoanCode, BookId, Borrower)
                                       VALUES (@LoanCode, @BookId, @Borrower)";

                using SqlCommand insertCommand = new SqlCommand(insertQuery, connection, transaction);
                insertCommand.Parameters.Add("@LoanCode", SqlDbType.NVarChar, 20).Value = loanCodes[i];
                insertCommand.Parameters.Add("@BookId", SqlDbType.Int).Value = 1;
                insertCommand.Parameters.Add("@Borrower", SqlDbType.NVarChar, 100).Value = "Anil";
                insertCommand.ExecuteNonQuery();
                Console.WriteLine("Book loan created");
                transaction.Commit();
                Console.WriteLine("Transaction committed successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Console.WriteLine("Error: " + ex.Message);
                Console.WriteLine("Transaction rolled back");
            }
        }
        string verifySql = "SELECT AvailableCopies FROM Books WHERE Id = 1";
        using SqlCommand verifyCmd = new SqlCommand(verifySql, connection);
        Console.WriteLine($"Book ID 1 Available Copies after transactions: {verifyCmd.ExecuteScalar()}");
    }
}