using System;
using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class WindowGenres : Window
    {
        private LibraryContext _context;

        public WindowGenres(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            LoadGenres();
        }

        private void LoadGenres()
        {
            try
            {
                GenresGrid.ItemsSource = _context.Genres.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new WindowEditGenres(_context);
            window.Owner = this;
            if (window.ShowDialog() == true)
                LoadGenres();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = GenresGrid.SelectedItem as Genre;
            if (selected == null)
            {
                MessageBox.Show("Выберите жанр!");
                return;
            }

            var window = new WindowEditGenres(_context, selected);
            window.Owner = this;
            if (window.ShowDialog() == true)
                LoadGenres();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = GenresGrid.SelectedItem as Genre;
            if (selected == null)
            {
                MessageBox.Show("Выберите жанр!");
                return;
            }

            var result = MessageBox.Show($"Удалить жанр \"{selected.Name}\"?",
                "Подтверждение", MessageBoxButton.YesNo);
            
            if (result == MessageBoxResult.Yes)
            {
                _context.Genres.Remove(selected);
                _context.SaveChanges();
                LoadGenres();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}