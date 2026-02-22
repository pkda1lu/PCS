using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class AuthorWindow : Window
    {
        private LibraryContext _context = new LibraryContext();

        public AuthorWindow()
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
            var authors = _context.Authors.ToList();
            DgAuthors.ItemsSource = authors;
        }

        private void DgAuthors_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgAuthors.SelectedItem is Author author)
            {
                TxtFirstName.Text = author.FirstName;
                TxtLastName.Text = author.LastName;
                DpBirthDate.SelectedDate = author.BirthDate;
                TxtCountry.Text = author.Country;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFirstName.Text) || string.IsNullOrWhiteSpace(TxtLastName.Text))
            {
                MessageBox.Show("Имя и Фамилия обязательны.");
                return;
            }

            var author = new Author
            {
                FirstName = TxtFirstName.Text,
                LastName = TxtLastName.Text,
                BirthDate = DpBirthDate.SelectedDate ?? DateTime.Now,
                Country = TxtCountry.Text
            };

            _context.Authors.Add(author);
            _context.SaveChanges();
            LoadData();
            ClearForm();
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (DgAuthors.SelectedItem is Author author)
            {
                author.FirstName = TxtFirstName.Text;
                author.LastName = TxtLastName.Text;
                author.BirthDate = DpBirthDate.SelectedDate ?? DateTime.Now;
                author.Country = TxtCountry.Text;

                _context.Authors.Update(author);
                _context.SaveChanges();
                LoadData();
                ClearForm();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (DgAuthors.SelectedItem is Author author)
            {
                if (MessageBox.Show("Удалить автора?", "Удаление", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _context.Authors.Remove(author);
                    _context.SaveChanges();
                    LoadData();
                    ClearForm();
                }
            }
        }

        private void ClearForm()
        {
            TxtFirstName.Text = "";
            TxtLastName.Text = "";
            DpBirthDate.SelectedDate = null;
            TxtCountry.Text = "";
            DgAuthors.SelectedItem = null;
        }
    }
}
