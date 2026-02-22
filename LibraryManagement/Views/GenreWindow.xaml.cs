using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class GenreWindow : Window
    {
        private LibraryContext _context = new LibraryContext();

        public GenreWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            _context = new LibraryContext();
            DgGenres.ItemsSource = _context.Genres.ToList();
        }

        private void DgGenres_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgGenres.SelectedItem is Genre genre)
            {
                TxtName.Text = genre.Name;
                TxtDescription.Text = genre.Description;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Название обязательно.");
                return;
            }

            var genre = new Genre
            {
                Name = TxtName.Text,
                Description = TxtDescription.Text
            };

            _context.Genres.Add(genre);
            _context.SaveChanges();
            LoadData();
            ClearForm();
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (DgGenres.SelectedItem is Genre genre)
            {
                genre.Name = TxtName.Text;
                genre.Description = TxtDescription.Text;

                _context.Genres.Update(genre);
                _context.SaveChanges();
                LoadData();
                ClearForm();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (DgGenres.SelectedItem is Genre genre)
            {
                if (MessageBox.Show("Удалить жанр?", "Удаление", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _context.Genres.Remove(genre);
                    _context.SaveChanges();
                    LoadData();
                    ClearForm();
                }
            }
        }

        private void ClearForm()
        {
            TxtName.Text = "";
            TxtDescription.Text = "";
            DgGenres.SelectedItem = null;
        }
    }
}
