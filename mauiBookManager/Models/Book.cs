using SQLite;

namespace mauiBookManager.Models;

public class Book
{
    [PrimaryKey, AutoIncrement]
    public int    Id     { get; set; }
    public string Title  { get; set; } = "";
    public string Author { get; set; } = "";
    public int    Year   { get; set; }
    public string Genre  { get; set; } = "Autre";
    public bool   IsRead { get; set; }
}
