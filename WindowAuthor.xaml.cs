using System;
using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class WindowAuthor : Window
    {
        private LibraryContext _context;

        public WindowAuthor(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            AuthorsGrid.ItemsSource = _context.Authors.ToList();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new WindowEditAuthor(_context);
            window.Owner = this;
            if (window.ShowDialog() == true)
                LoadAuthors();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = AuthorsGrid.SelectedItem as Author;
            if (selected == null)
            {
                MessageBox.Show("Выберите автора!");
                return;
            }

            var window = new WindowEditAuthor(_context, selected);
            window.Owner = this;
            if (window.ShowDialog() == true)
                LoadAuthors();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = AuthorsGrid.SelectedItem as Author;
            if (selected == null)
            {
                MessageBox.Show("Выберите автора!");
                return;
            }

            var result = MessageBox.Show($"Удалить автора {selected.FirstName} {selected.LastName}?",
                "Подтверждение", MessageBoxButton.YesNo);
            
            if (result == MessageBoxResult.Yes)
            {
                _context.Authors.Remove(selected);
                _context.SaveChanges();
                LoadAuthors();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}