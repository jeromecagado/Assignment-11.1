using Assignment_11._1.Data;
using Assignment_11._1.Models;
using System.Collections.ObjectModel;

namespace Assignment_11._1.Views;

public partial class BooksPage : ContentPage
{
    private readonly IBookRepository _repo;
    private readonly ObservableCollection<Book> _items = new();

    public BooksPage(IBookRepository repo)
    {
        InitializeComponent();
        _repo = repo;
        BooksList.ItemsSource = _items;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        _items.Clear();
        foreach (var b in await _repo.GetAllAsync())
            _items.Add(b);
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var isbn = IsbnEntry.Text?.Trim();
        var name = NameEntry.Text?.Trim();
        var author = AuthorEntry.Text?.Trim();
        var desc = string.IsNullOrWhiteSpace(DescEditor.Text) ? null : DescEditor.Text.Trim();

        if (string.IsNullOrWhiteSpace(isbn) ||
            string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(author))
        {
            await DisplayAlert("Missing data", "ISBN, Name, and Author are required.", "OK");
            return;
        }

        try
        {
            if (await _repo.ExistsAsync(isbn))
            {
                await _repo.UpdateAsync(new Book { ISBN = isbn, Name = name, Author = author, Description = desc });
            }
            else
            {
                await _repo.AddAsync(new Book { ISBN = isbn, Name = name, Author = author, Description = desc });
            }

            await LoadAsync();
            ClearFields();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var isbn = IsbnEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(isbn)) return;

        await _repo.DeleteAsync(isbn);
        await LoadAsync();
        ClearFields();
    }

    private void OnClearClicked(object sender, EventArgs e) => ClearFields();

    private void ClearFields()
    {
        IsbnEntry.Text = string.Empty;
        NameEntry.Text = string.Empty;
        AuthorEntry.Text = string.Empty;
        DescEditor.Text = string.Empty;
        BooksList.SelectedItem = null;
    }

    private void OnSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Book b)
        {
            IsbnEntry.Text = b.ISBN;
            NameEntry.Text = b.Name;
            AuthorEntry.Text = b.Author;
            DescEditor.Text = b.Description;
        }
    }

    private async void OnRefreshClicked(object sender, EventArgs e) => await LoadAsync();
}
