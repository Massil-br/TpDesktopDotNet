using System.Windows.Input;
using mauiBookManager.Data;
using mauiBookManager.Models;

namespace mauiBookManager.ViewModels;

public class MainViewModel : BaseViewModel
{
    readonly BookRepository _repository;

    IReadOnlyList<Book> _books = [];
    public IReadOnlyList<Book> Books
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

    string _title      = "";
    string _author     = "";
    string _yearText   = DateTime.Now.Year.ToString();
    string _genre      = "Autre";
    bool   _isRead;
    string _searchTerm = "";
    bool   _showReadOnly;
    int    _totalInDb;
    int    _readInDb;

    public string Title    { get => _title;    set => SetField(ref _title,    value); }
    public string Author   { get => _author;   set => SetField(ref _author,   value); }
    public string YearText { get => _yearText; set => SetField(ref _yearText, value); }
    public string Genre    { get => _genre;    set => SetField(ref _genre,    value); }
    public bool   IsRead   { get => _isRead;   set => SetField(ref _isRead,   value); }

    public string SearchTerm
    {
        get => _searchTerm;
        set { SetField(ref _searchTerm, value); LoadBooks(); }
    }

    public bool ShowReadOnly
    {
        get => _showReadOnly;
        set { SetField(ref _showReadOnly, value); LoadBooks(); }
    }

    public string StatsText =>
        $"{_totalInDb} livre(s)  |  {_readInDb} lu(s)  |  {Books.Count} affiché(s)";

    public IReadOnlyList<string> Genres { get; } =
        ["Roman", "SF", "Fantasy", "Policier", "Autre"];

    public ICommand AddCommand    { get; }
    public ICommand UpdateCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand ClearCommand  { get; }
    public ICommand BookTappedCommand { get; }

    public MainViewModel()
    {
        _repository = new BookRepository();
        LoadBooks();

        AddCommand = new Command(async () =>
        {
            var (valid, year, msg) = ValidateForm();
            if (!valid) { await ShowAlert("Validation", msg); return; }

            _repository.Add(new Book
            {
                Title = Title, Author = Author,
                Year = year, Genre = Genre, IsRead = IsRead
            });
            ClearForm();
            LoadBooks();
        });

        UpdateCommand = new Command(async () =>
        {
            if (SelectedBook == null) return;
            var (valid, year, msg) = ValidateForm();
            if (!valid) { await ShowAlert("Validation", msg); return; }

            SelectedBook.Title  = Title;
            SelectedBook.Author = Author;
            SelectedBook.Year   = year;
            SelectedBook.Genre  = Genre;
            SelectedBook.IsRead = IsRead;
            _repository.Update(SelectedBook);
            ClearForm();
            LoadBooks();
        }, () => SelectedBook != null);

        DeleteCommand = new Command(async () =>
        {
            if (SelectedBook == null) return;
            bool confirmed = await Shell.Current.DisplayAlertAsync(
                "Confirmation",
                $"Supprimer \"{SelectedBook.Title}\" ?",
                "Oui", "Non");
            if (!confirmed) return;
            _repository.Delete(SelectedBook.Id);
            ClearForm();
            LoadBooks();
        }, () => SelectedBook != null);

        ClearCommand = new Command(ClearForm);

        BookTappedCommand = new Command<Book>(async book =>
        {
            if (book == null) return;
            SelectedBook = book;
            var details = $"Auteur : {book.Author}\nAnnée  : {book.Year}\nGenre  : {book.Genre}\nLu     : {(book.IsRead ? "Oui" : "Non")}";
            await Shell.Current.DisplayAlertAsync(book.Title, details, "Fermer");
        });
    }

    void LoadBooks()
    {
        var list = string.IsNullOrWhiteSpace(SearchTerm)
            ? _repository.GetAll()
            : _repository.GetBySearch(SearchTerm);

        _totalInDb = list.Count;
        _readInDb  = list.Count(b => b.IsRead);

        Books = _showReadOnly ? list.Where(b => b.IsRead).ToList() : list;
        OnPropertyChanged(nameof(StatsText));
    }

    (bool valid, int year, string message) ValidateForm()
    {
        var errors = new List<string>();

        if (Title.Trim().Length < 2)
            errors.Add("Titre : minimum 2 caractères.");

        if (Author.Trim().Length < 2)
            errors.Add("Auteur : minimum 2 caractères.");

        if (!int.TryParse(YearText, out var year) || year < 1800 || year > DateTime.Now.Year)
            errors.Add($"Année : entier entre 1800 et {DateTime.Now.Year}.");

        if (errors.Count > 0)
            return (false, 0, "Corrigez les champs suivants :\n- " + string.Join("\n- ", errors));

        return (true, year, "");
    }

    void LoadFormFromBook(Book book)
    {
        Title    = book.Title;
        Author   = book.Author;
        YearText = book.Year.ToString();
        Genre    = book.Genre;
        IsRead   = book.IsRead;
    }

    void ClearForm()
    {
        Title    = "";
        Author   = "";
        YearText = DateTime.Now.Year.ToString();
        Genre    = "Autre";
        IsRead   = false;
        SelectedBook = null;
    }

    static Task ShowAlert(string title, string msg) =>
        Shell.Current.DisplayAlertAsync(title, msg, "OK");
}
