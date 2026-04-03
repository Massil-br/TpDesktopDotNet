using System.ComponentModel;

namespace BookManager;

public class MainForm : Form
{
    readonly BindingList<Book> _books = new();
    TextBox titleTextBox = null!;
    TextBox authorTextBox = null!;
    TextBox yearTextBox = null!;
    ComboBox genreComboBox = null!;
    CheckBox readCheckBox = null!;
    Button addButton = null!;
    Button editButton = null!;
    Button deleteButton = null!;
    DataGridView booksGrid = null!;
    int _editIndex = -1;

    public MainForm()
    {
        BuildUi();
        RefreshActions();
    }

    void BuildUi()
    {
        Text = "Gestionnaire de livres";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 620);
        Font = new Font("Segoe UI", 10F);
        Padding = new Padding(12);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var left = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            AutoSize = false,
            Padding = new Padding(0, 0, 12, 0)
        };
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(left, 0, 0);

        var heading = new Label
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Font = new Font(Font, FontStyle.Bold),
            Text = "Gestion des livres",
            Padding = new Padding(0, 0, 0, 12)
        };
        left.Controls.Add(heading, 0, 0);

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = 5,
            AutoSize = true
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        left.Controls.Add(fields, 0, 1);

        titleTextBox  = new TextBox { Dock = DockStyle.Fill };
        authorTextBox = new TextBox { Dock = DockStyle.Fill };
        yearTextBox   = new TextBox { Dock = DockStyle.Fill };
        genreComboBox = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        genreComboBox.Items.AddRange(new object[] { "Roman", "SF", "Fantasy", "Policier", "Autre" });
        genreComboBox.SelectedIndex = -1;
        readCheckBox = new CheckBox { Text = "Lu ?", AutoSize = true, Anchor = AnchorStyles.Left };

        AddRow(fields, 0, "Titre",  titleTextBox);
        AddRow(fields, 1, "Auteur", authorTextBox);
        AddRow(fields, 2, "Année",  yearTextBox);
        AddRow(fields, 3, "Genre",  genreComboBox);
        AddRow(fields, 4, "Lu",     readCheckBox);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            WrapContents = false,
            Padding = new Padding(0, 10, 0, 10)
        };
        addButton    = new Button { Text = "Ajouter",   Width = 96, Height = 34 };
        editButton   = new Button { Text = "Modifier",  Width = 96, Height = 34, Enabled = false };
        deleteButton = new Button { Text = "Supprimer", Width = 96, Height = 34, Enabled = false };
        buttons.Controls.AddRange(new Control[] { addButton, editButton, deleteButton });
        left.Controls.Add(buttons, 0, 2);

        var hint = new Label
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Text = "Double-cliquez un livre pour passer en mode édition."
        };
        left.Controls.Add(hint, 0, 3);
        left.Controls.Add(new Panel { Dock = DockStyle.Fill }, 0, 4);

        booksGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };
        booksGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Book.Title),  HeaderText = "Titre" });
        booksGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Book.Author), HeaderText = "Auteur" });
        booksGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Book.Year),   HeaderText = "Année",  FillWeight = 70 });
        booksGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Book.Genre),  HeaderText = "Genre",  FillWeight = 90 });
        booksGrid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = nameof(Book.IsRead), HeaderText = "Lu ?",  FillWeight = 55 });
        booksGrid.DataSource = _books;
        root.Controls.Add(booksGrid, 1, 0);

        addButton.Click    += AddBook;
        editButton.Click   += UpdateBook;
        deleteButton.Click += DeleteBook;
        booksGrid.SelectionChanged   += (_, _) => RefreshActions();
        booksGrid.CellDoubleClick    += BooksGrid_CellDoubleClick;
    }

    static void AddRow(TableLayoutPanel table, int row, string labelText, Control control)
    {
        var label = new Label
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = true,
            Padding = new Padding(0, 6, 8, 6)
        };
        table.Controls.Add(label,   0, row);
        table.Controls.Add(control, 1, row);
    }

    void AddBook(object? sender, EventArgs e)
    {
        if (_editIndex >= 0)
        {
            MessageBox.Show("Terminez la modification en cours avant d'ajouter un nouveau livre.", "Mode édition", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!TryReadForm(out var book, out var message))
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _books.Add(book);
        SelectRow(_books.Count - 1);
        ClearForm();
    }

    void UpdateBook(object? sender, EventArgs e)
    {
        if (_editIndex < 0 || _editIndex >= _books.Count)
        {
            MessageBox.Show("Double-cliquez d'abord un livre pour le modifier.", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!TryReadForm(out var book, out var message))
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var current = _books[_editIndex];
        current.Title  = book.Title;
        current.Author = book.Author;
        current.Year   = book.Year;
        current.Genre  = book.Genre;
        current.IsRead = book.IsRead;
        var updatedIndex = _editIndex;
        ClearForm();
        SelectRow(updatedIndex);
    }

    void DeleteBook(object? sender, EventArgs e)
    {
        var index = GetSelectedIndex();
        if (index < 0)
            return;

        var book = _books[index];
        var result = MessageBox.Show($"Supprimer \"{book.Title}\" ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
            return;

        if (_editIndex == index)
            ClearForm();
        else if (_editIndex > index)
            _editIndex--;

        _books.RemoveAt(index);
        RefreshActions();
    }

    void BooksGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _books.Count)
            return;

        _editIndex = e.RowIndex;
        LoadForm(_books[_editIndex]);
    }

    bool TryReadForm(out Book book, out string message)
    {
        var errors = new List<string>();
        var title   = titleTextBox.Text.Trim();
        var author  = authorTextBox.Text.Trim();
        var yearText    = yearTextBox.Text.Trim();
        var currentYear = DateTime.Now.Year;

        if (title.Length < 2)
            errors.Add("Titre : minimum 2 caractères.");

        if (author.Length < 2)
            errors.Add("Auteur : minimum 2 caractères.");

        if (!int.TryParse(yearText, out var year) || year < 1800 || year > currentYear)
            errors.Add($"Année : entier entre 1800 et {currentYear}.");

        if (genreComboBox.SelectedIndex < 0)
            errors.Add("Genre : veuillez sélectionner une valeur.");

        if (errors.Count > 0)
        {
            book    = new Book();
            message = "Corrigez les champs suivants :\n- " + string.Join("\n- ", errors);
            return false;
        }

        book = new Book
        {
            Title  = title,
            Author = author,
            Year   = year,
            Genre  = genreComboBox.SelectedItem!.ToString()!,
            IsRead = readCheckBox.Checked
        };
        message = string.Empty;
        return true;
    }

    void LoadForm(Book book)
    {
        titleTextBox.Text  = book.Title;
        authorTextBox.Text = book.Author;
        yearTextBox.Text   = book.Year.ToString();
        genreComboBox.SelectedItem = book.Genre;
        if (genreComboBox.SelectedIndex < 0)
            genreComboBox.SelectedIndex = -1;
        readCheckBox.Checked = book.IsRead;
        RefreshActions();
    }

    void ClearForm()
    {
        titleTextBox.Clear();
        authorTextBox.Clear();
        yearTextBox.Clear();
        genreComboBox.SelectedIndex = -1;
        readCheckBox.Checked = false;
        _editIndex = -1;
        RefreshActions();
    }

    void RefreshActions()
    {
        var hasSelection = GetSelectedIndex() >= 0;
        var inEditMode   = _editIndex >= 0;
        addButton.Enabled    = !inEditMode;
        editButton.Enabled   = inEditMode;
        deleteButton.Enabled = hasSelection && !inEditMode;
    }

    int GetSelectedIndex() => booksGrid.CurrentRow?.Index ?? -1;

    void SelectRow(int index)
    {
        if (index < 0 || index >= booksGrid.Rows.Count)
            return;

        booksGrid.ClearSelection();
        booksGrid.Rows[index].Selected = true;
        booksGrid.CurrentCell = booksGrid.Rows[index].Cells[0];
        RefreshActions();
    }
}
