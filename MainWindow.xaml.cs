using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class MainWindow : Window
    {
        private LibraryContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new LibraryContext();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загрузка книг с авторами и жанрами
                BooksGrid.ItemsSource = _context.Books
                    .Include(b => b.Author)
                    .Include(b => b.BookGenres)
                    .ThenInclude(bg => bg.Genre)
                    .ToList();

                // Загрузка фильтров
                GenreFilter.ItemsSource = _context.Genres.ToList();
                AuthorFilter.ItemsSource = _context.Authors.ToList();

                // Обновляем отображение жанров вручную
                UpdateGenresDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateGenresDisplay()
        {
            // Вручную обновляем колонку жанров
            foreach (var item in BooksGrid.Items)
            {
                var book = item as Book;
                if (book != null)
                {
                    // Здесь можно добавить логику если нужно
                }
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var query = _context.Books
                    .Include(b => b.Author)
                    .Include(b => b.BookGenres)
                    .ThenInclude(bg => bg.Genre)
                    .AsQueryable();

                // Фильтр по жанру
                if (GenreFilter.SelectedItem != null)
                {
                    var selectedGenre = (Genre)GenreFilter.SelectedItem;
                    query = query.Where(b => b.BookGenres.Any(bg => bg.GenreId == selectedGenre.Id));
                }

                // Фильтр по автору
                if (AuthorFilter.SelectedItem != null)
                {
                    var selectedAuthor = (Author)AuthorFilter.SelectedItem;
                    query = query.Where(b => b.AuthorId == selectedAuthor.Id);
                }

                // Поиск по названию
                if (!string.IsNullOrWhiteSpace(SearchBox.Text))
                {
                    string searchText = SearchBox.Text.ToLower();
                    query = query.Where(b => b.Title.ToLower().Contains(searchText));
                }

                var result = query.ToList();
                BooksGrid.ItemsSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            GenreFilter.SelectedItem = null;
            AuthorFilter.SelectedItem = null;
            SearchBox.Text = "";
            LoadData();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!_context.Authors.Any())
                {
                    var result = MessageBox.Show("Нет ни одного автора. Хотите перейти к добавлению авторов?", 
                        "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    
                    if (result == MessageBoxResult.Yes)
                    {
                        AuthorsButton_Click(sender, e);
                    }
                    return;
                }

                if (!_context.Genres.Any())
                {
                    var result = MessageBox.Show("Нет ни одного жанра. Хотите перейти к добавлению жанров?", 
                        "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    
                    if (result == MessageBoxResult.Yes)
                    {
                        GenresButton_Click(sender, e);
                    }
                    return;
                }

                var window = new WindowBook(_context);
                window.Owner = this;
                if (window.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = BooksGrid.SelectedItem as Book;
                if (selected == null)
                {
                    MessageBox.Show("Выберите книгу для редактирования!", 
                        "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var window = new WindowBook(_context, selected);
                window.Owner = this;
                if (window.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = BooksGrid.SelectedItem as Book;
                if (selected == null)
                {
                    MessageBox.Show("Выберите книгу для удаления!", 
                        "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Удалить книгу \"{selected.Title}\"?\nЭто действие нельзя отменить.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _context.Books.Remove(selected);
                    _context.SaveChanges();
                    LoadData();
                    
                    MessageBox.Show("Книга успешно удалена!", 
                        "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AuthorsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = new WindowAuthor(_context);
                window.Owner = this;
                window.ShowDialog();
                
                LoadData();
                AuthorFilter.ItemsSource = _context.Authors.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна авторов: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenresButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = new WindowGenres(_context);
                window.Owner = this;
                window.ShowDialog();
                
                LoadData();
                GenreFilter.ItemsSource = _context.Genres.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна жанров: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BooksGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (BooksGrid.SelectedItem != null)
            {
                EditButton_Click(sender, e);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _context?.Dispose();
        }
    }
}