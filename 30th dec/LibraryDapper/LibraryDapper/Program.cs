using System;
using Dapper;
using Microsoft.Data.SqlClient;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int AvailableCopies { get; set; }
}

class Program
{
    public static async Task Main(string[] args)
    {
        string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=LibraryPracticeDB;Trusted_Connection=True;Encrypt=False;";
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        Console.WriteLine("Connected to LibraryPracticeDB");

        var books = connection.Query<Book>("SELECT Id, Title, Category, AvailableCopies FROM Books");
        foreach (var b in books)
        {
            Console.WriteLine($"{b.Id} | {b.Title} | {b.Category} | Copies: {b.AvailableCopies}");
        }

        Console.Write("Enter book ID: ");
        int searchId = int.Parse(Console.ReadLine()!);
        var book = connection.QueryFirstOrDefault<Book>("SELECT Id, Title, Category, AvailableCopies FROM Books WHERE Id = @id", new { id = searchId });
        if (book == null)
        {
            Console.WriteLine("Book does not exist.");
        }
        else
        {
            Console.WriteLine($"Found: {book.Title} ({book.Category}) - {book.AvailableCopies} copies");
        }

        string insertSql = "INSERT INTO Books (Title, Category, AvailableCopies) VALUES (@title, @cat, @copies); SELECT CAST(SCOPE_IDENTITY() AS INT);";
        int newId = connection.QuerySingle<int>(insertSql, new { title = "Computer Networks", cat = "Technology", copies = 4 });
        Console.WriteLine($"Inserted 'Computer Networks' with ID: {newId}");
        int updated = connection.Execute("UPDATE Books SET AvailableCopies = @copies WHERE Id = @id", new { copies = 9, id = newId });
        Console.WriteLine($"Updated copies to 9. Rows affected: {updated}");
        int deleted = connection.Execute("DELETE FROM Books WHERE Id = @id", new { id = newId });
        Console.WriteLine($"Deleted book ID {newId}. Rows affected: {deleted}");

        connection.Close();

        await connection.OpenAsync();
        int asyncInserted = await connection.ExecuteAsync(
            "INSERT INTO Books (Title, Category, AvailableCopies) VALUES (@title, @cat, @copies)",
            new { title = "Nature Guide", cat = "Science", copies = 3 });
        Console.WriteLine($"Async inserted 'Nature Guide'. Rows affected: {asyncInserted}");

        var asyncBooks = await connection.QueryAsync<Book>("SELECT Id, Title, Category, AvailableCopies FROM Books");
        foreach (var b in asyncBooks)
        {
            Console.WriteLine($"{b.Id} | {b.Title} | {b.Category} | Copies: {b.AvailableCopies}");
        }
    }
}