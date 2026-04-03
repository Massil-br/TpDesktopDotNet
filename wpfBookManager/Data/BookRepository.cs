using System.IO;
using Microsoft.Data.Sqlite;
using wpfBookManager.Models;

namespace wpfBookManager.Data;

public class BookRepository
{
    readonly string _connectionString;

    public BookRepository()
    {
        var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "books.db");
        _connectionString = $"Data Source={dbPath}";
    }

    public void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS books (
                id      INTEGER PRIMARY KEY AUTOINCREMENT,
                title   TEXT    NOT NULL,
                author  TEXT    NOT NULL,
                year    INTEGER NOT NULL DEFAULT 0,
                genre   TEXT    NOT NULL DEFAULT 'Autre',
                is_read INTEGER NOT NULL DEFAULT 0
            )
            """;
        cmd.ExecuteNonQuery();
    }

    public List<Book> GetAll()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT id, title, author, year, genre, is_read FROM books ORDER BY title";
        return ReadBooks(cmd);
    }

    public List<Book> GetBySearch(string term)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT id, title, author, year, genre, is_read FROM books
            WHERE title LIKE $term OR author LIKE $term
            ORDER BY title
            """;
        cmd.Parameters.AddWithValue("$term", $"%{term}%");
        return ReadBooks(cmd);
    }

    public void Add(Book book)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO books (title, author, year, genre, is_read)
            VALUES ($title, $author, $year, $genre, $is_read)
            """;
        cmd.Parameters.AddWithValue("$title",   book.Title);
        cmd.Parameters.AddWithValue("$author",  book.Author);
        cmd.Parameters.AddWithValue("$year",    book.Year);
        cmd.Parameters.AddWithValue("$genre",   book.Genre);
        cmd.Parameters.AddWithValue("$is_read", book.IsRead ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public void Update(Book book)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            UPDATE books
            SET title=$title, author=$author, year=$year, genre=$genre, is_read=$is_read
            WHERE id=$id
            """;
        cmd.Parameters.AddWithValue("$id",      book.Id);
        cmd.Parameters.AddWithValue("$title",   book.Title);
        cmd.Parameters.AddWithValue("$author",  book.Author);
        cmd.Parameters.AddWithValue("$year",    book.Year);
        cmd.Parameters.AddWithValue("$genre",   book.Genre);
        cmd.Parameters.AddWithValue("$is_read", book.IsRead ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM books WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    static List<Book> ReadBooks(SqliteCommand cmd)
    {
        var books = new List<Book>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            books.Add(new Book
            {
                Id     = reader.GetInt32(0),
                Title  = reader.GetString(1),
                Author = reader.GetString(2),
                Year   = reader.GetInt32(3),
                Genre  = reader.GetString(4),
                IsRead = reader.GetInt32(5) == 1
            });
        }
        return books;
    }
}
