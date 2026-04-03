using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using wpfBookManager.Data;
using wpfBookManager.Models;

namespace wpfBookManager.ViewModels;

public class MainViewModel : BaseViewModel
{
    readonly BookRepository _repository;

    ObservableCollection<Book> _books = [];
    public ObservableCollection<Book> Books
    {
        get => _books;
        private set => SetField(ref _books, value);
    }

    Book? _selectedBook;
    public Book? SelectedBook
    {
        get => _selectedBook;
        set
        {
            if (!SetField(ref _selectedBook, value)) return;
            if (value != null) LoadFormFromBook(value);
        }
    }

    string _title  = "";
    string _author = "";
    int    _year   = DateTime.Now.Year;
    string _genre  = "Autre";
    bool   _isRead;
    string _searchTerm = "";

    public string Title  { get => _title;  set => SetField(ref _title,  value); }
    public string Author { get => _author; set => SetField(ref _author, value); }
    public int    Year   { get => _year;   set => SetField(ref _year,   value); }
    public string Genre  { get => _genre;  set => SetField(ref _genre,  value); }
    public bool   IsRead { get => _isRead; set => SetField(ref _isRead, value); }

    public string SearchTerm
    {
        get => _searchTerm;
        set
        {
            SetField(ref _searchTerm, value);
            LoadBooks();
        }
    }

    public IReadOnlyList<string> Genres { get; } = ["Roman", "SF", "Fantasy", "Policier", "Autre"];

    public int    TotalBooks      => _books.Count;
    public int    BooksRead       => _books.Count(b => b.IsRead);
    public double PercentageRead  => TotalBooks == 0 ? 0 : Math.Round((double)BooksRead / TotalBooks * 100, 1);

    public ICommand AddCommand    { get; }
    public ICommand UpdateCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand ClearCommand  { get; }

    public MainViewModel()
    {
        _repository = new BookRepository();
        _repository.InitializeDatabase();
        LoadBooks();

        AddCommand    = new RelayCommand(_ => AddBook(),    _ => Title.Length >= 2 && Author.Length >= 2);
        UpdateCommand = new RelayCommand(_ => UpdateBook(), _ => SelectedBook != null);
        DeleteCommand = new RelayCommand(_ => DeleteBook(), _ => SelectedBook != null);
        ClearCommand  = new RelayCommand(_ => ClearForm());
    }

    void LoadBooks()
    {
        var list = string.IsNullOrWhiteSpace(SearchTerm)
            ? _repository.GetAll()
            : _repository.GetBySearch(SearchTerm);

        Books = new ObservableCollection<Book>(list);
        RefreshStats();
    }

    void RefreshStats()
    {
        OnPropertyChanged(nameof(TotalBooks));
        OnPropertyChanged(nameof(BooksRead));
        OnPropertyChanged(nameof(PercentageRead));
    }

    void AddBook()
    {
        _repository.Add(new Book
        {
            Title  = Title,
            Author = Author,
            Year   = Year,
            Genre  = Genre,
            IsRead = IsRead
        });
        ClearForm();
        LoadBooks();
    }

    void UpdateBook()
    {
        if (SelectedBook == null) return;

        SelectedBook.Title  = Title;
        SelectedBook.Author = Author;
        SelectedBook.Year   = Year;
        SelectedBook.Genre  = Genre;
        SelectedBook.IsRead = IsRead;
        _repository.Update(SelectedBook);
        ClearForm();
        LoadBooks();
    }

    void DeleteBook()
    {
        if (SelectedBook == null) return;

        var result = MessageBox.Show(
            $"Supprimer \"{SelectedBook.Title}\" de {SelectedBook.Author} ?",
            "Confirmation de suppression",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        _repository.Delete(SelectedBook.Id);
        ClearForm();
        LoadBooks();
    }

    void LoadFormFromBook(Book book)
    {
        Title  = book.Title;
        Author = book.Author;
        Year   = book.Year;
        Genre  = book.Genre;
        IsRead = book.IsRead;
    }

    void ClearForm()
    {
        Title  = "";
        Author = "";
        Year   = DateTime.Now.Year;
        Genre  = "Autre";
        IsRead = false;
        SelectedBook = null;
    }
}
