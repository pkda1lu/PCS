using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Views;

namespace LibraryManagement
{
    public partial class MainWindow : Window
    {
        private LibraryContext _context = new LibraryContext();

        public MainWindow()
        {
            InitializeComponent();
            _context.Database.EnsureCreated();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        public void LoadData()
        {
            // Reset context to get fresh data
            _context = new LibraryContext();
            _context.Books.Include(b => b.Author).Include(b => b.Genre).Load();
            
            var authors = _context.Authors.ToList();
            authors.Insert(0, new Author { Id = 0, FirstName = "Все", LastName = "авторы" });
            CmbAuthorFilter.ItemsSource = authors;
            
            if(CmbAuthorFilter.SelectedIndex == -1) CmbAuthorFilter.SelectedIndex = 0;

            var genres = _context.Genres.ToList();
            genres.Insert(0, new Genre { Id = 0, Name = "Все жанры" });
            CmbGenreFilter.ItemsSource = genres;
            
            if(CmbGenreFilter.SelectedIndex == -1) CmbGenreFilter.SelectedIndex = 0;

            FilterBooks(null, null);
        }

        private void FilterBooks(object sender, RoutedEventArgs e)
        {
            if (_context == null || DgBooks == null) return;

            var query = _context.Books.Include(b => b.Author).Include(b => b.Genre).AsQueryable();

            if (!string.IsNullOrWhiteSpace(TxtSearch.Text))
                query = query.Where(b => b.Title.Contains(TxtSearch.Text) || (b.ISBN != null && b.ISBN.Contains(TxtSearch.Text)));

            if (CmbAuthorFilter.SelectedItem is Author author && author.Id != 0)
                query = query.Where(b => b.AuthorId == author.Id);

            if (CmbGenreFilter.SelectedItem is Genre genre && genre.Id != 0)
                query = query.Where(b => b.GenreId == genre.Id);

            DgBooks.ItemsSource = query.ToList();
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            CmbAuthorFilter.SelectedIndex = 0;
            CmbGenreFilter.SelectedIndex = 0;
            FilterBooks(null, null);
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (DgBooks.SelectedItem is Book selectedBook)
            {
                if (MessageBox.Show("Вы уверены?", "Удаление", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _context.Books.Remove(selectedBook);
                    _context.SaveChanges();
                    LoadData();
                }
            }
        }
        
        private void AddBook_Click(object sender, RoutedEventArgs e) 
        { 
            var window = new BookWindow(null);
            if (window.ShowDialog() == true)
            {
                LoadData();
            }
        }
        
        private void EditBook_Click(object sender, RoutedEventArgs e) 
        { 
            if (DgBooks.SelectedItem is Book selectedBook)
            {
                var window = new BookWindow(selectedBook);
                if (window.ShowDialog() == true)
                {
                    LoadData();
                }
            }
        }
        
        private void ManageAuthors_Click(object sender, RoutedEventArgs e) 
        { 
            new AuthorWindow().ShowDialog();
            LoadData();
        }
        
        private void ManageGenres_Click(object sender, RoutedEventArgs e) 
        { 
            new GenreWindow().ShowDialog();
            LoadData();
        }
    }
}