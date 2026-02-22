using System;
using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class BookWindow : Window
    {
        private LibraryContext _context = new LibraryContext();
        private Book _currentBook;

        public BookWindow(Book book)
        {
            InitializeComponent();
            _currentBook = book;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CmbAuthor.ItemsSource = _context.Authors.ToList();
            CmbGenre.ItemsSource = _context.Genres.ToList();

            if (_currentBook != null)
            {
                TxtTitle.Text = _currentBook.Title;
                CmbAuthor.SelectedValue = _currentBook.AuthorId;
                CmbGenre.SelectedValue = _currentBook.GenreId;
                TxtPublishYear.Text = _currentBook.PublishYear.ToString();
                TxtISBN.Text = _currentBook.ISBN;
                TxtQuantity.Text = _currentBook.QuantityInStock.ToString();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTitle.Text) || 
                CmbAuthor.SelectedValue == null || 
                CmbGenre.SelectedValue == null)
            {
                MessageBox.Show("Заполните все обязательные поля (Название, Автор, Жанр).");
                return;
            }

            if (!int.TryParse(TxtPublishYear.Text, out int year)) year = DateTime.Now.Year;
            if (!int.TryParse(TxtQuantity.Text, out int qty)) qty = 0;

            if (_currentBook == null)
            {
                _currentBook = new Book();
                _context.Books.Add(_currentBook);
            }
            else
            {
                _context.Books.Update(_currentBook);
            }

            _currentBook.Title = TxtTitle.Text;
            _currentBook.AuthorId = (int)CmbAuthor.SelectedValue;
            _currentBook.GenreId = (int)CmbGenre.SelectedValue;
            _currentBook.PublishYear = year;
            _currentBook.ISBN = TxtISBN.Text;
            _currentBook.QuantityInStock = qty;

            _context.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
