using SQLite;
using mauiBookManager.Models;

namespace mauiBookManager.Data;

public class BookRepository
{
    readonly SQLiteConnection _db;

    public BookRepository()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "books.db");
        _db = new SQLiteConnection(dbPath);
        _db.CreateTable<Book>();
    }

    public List<Book> GetAll() =>
        [.. _db.Table<Book>().OrderBy(b => b.Title)];

    public List<Book> GetBySearch(string term) =>
        [.. _db.Table<Book>()
            .ToList()
            .Where(b => b.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
                     || b.Author.Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderBy(b => b.Title)];

    public void Add(Book book)    => _db.Insert(book);
    public void Update(Book book) => _db.Update(book);
    public void Delete(int id)    => _db.Delete<Book>(id);
}
