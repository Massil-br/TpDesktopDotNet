using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookManager;

public sealed class Book : INotifyPropertyChanged
{
    string _title  = string.Empty;
    string _author = string.Empty;
    int    _year;
    string _genre  = string.Empty;
    bool   _isRead;

    public string Title
    {
        get => _title;
        set => SetField(ref _title, value);
    }

    public string Author
    {
        get => _author;
        set => SetField(ref _author, value);
    }

    public int Year
    {
        get => _year;
        set => SetField(ref _year, value);
    }

    public string Genre
    {
        get => _genre;
        set => SetField(ref _genre, value);
    }

    public bool IsRead
    {
        get => _isRead;
        set => SetField(ref _isRead, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
