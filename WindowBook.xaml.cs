using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class WindowBook : Window
    {
        private LibraryContext _context;
        private Book _currentBook;
        private bool _isEditMode;

        // Для добавления
        public WindowBook(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            _isEditMode = false;
            _currentBook = new Book();
            TitleText.Text = "Добавление книги";
            LoadComboBoxes();
        }

        // Для редактирования
        public WindowBook(LibraryContext context, Book book)
        {
            InitializeComponent();
            _context = context;
            _currentBook = book;
            _isEditMode = true;
            TitleText.Text = "Редактирование книги";
            LoadComboBoxes();
            LoadBookData();
        }

        private void LoadComboBoxes()
        {
            try
            {
                // Загрузка авторов
                AuthorBox.ItemsSource = _context.Authors.ToList();
                
                // Загрузка всех жанров
                GenresListBox.ItemsSource = _context.Genres.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void LoadBookData()
        {
            try
            {
                // Загрузка основных данных книги
                TitleBox.Text = _currentBook.Title;
                AuthorBox.SelectedValue = _currentBook.AuthorId;
                YearBox.Text = _currentBook.PublishYear.ToString();
                IsbnBox.Text = _currentBook.ISBN;
                QuantityBox.Text = _currentBook.QuantityInStock.ToString();

                // Загрузка жанров книги (если редактирование)
                if (_isEditMode)
                {
                    // Загружаем жанры текущей книги
                    var bookGenreIds = _context.BookGenres
                        .Where(bg => bg.BookId == _currentBook.Id)
                        .Select(bg => bg.GenreId)
                        .ToList();

                    // Выделяем жанры в списке
                    foreach (var item in GenresListBox.Items)
                    {
                        var genre = (Genre)item;
                        if (bookGenreIds.Contains(genre.Id))
                        {
                            GenresListBox.SelectedItems.Add(genre);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных книги: {ex.Message}");
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show("Введите название!");
                return false;
            }

            if (AuthorBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите автора!");
                return false;
            }

            if (GenresListBox.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один жанр!");
                return false;
            }

            if (!int.TryParse(YearBox.Text, out int year) || year < 1000 || year > 2100)
            {
                MessageBox.Show("Введите корректный год (1000-2100)!");
                return false;
            }

            if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество!");
                return false;
            }

            return true;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateFields()) return;

                // Заполняем основные данные книги
                _currentBook.Title = TitleBox.Text.Trim();
                _currentBook.AuthorId = (int)AuthorBox.SelectedValue;
                _currentBook.PublishYear = int.Parse(YearBox.Text);
                _currentBook.ISBN = IsbnBox.Text.Trim();
                _currentBook.QuantityInStock = int.Parse(QuantityBox.Text);

                if (!_isEditMode)
                {
                    // Добавление новой книги
                    _context.Books.Add(_currentBook);
                    _context.SaveChanges(); // Сохраняем чтобы получить ID книги
                }

                // Обновляем жанры книги
                // Удаляем старые связи с жанрами
                var oldGenres = _context.BookGenres.Where(bg => bg.BookId == _currentBook.Id);
                _context.BookGenres.RemoveRange(oldGenres);

                // Добавляем новые связи с выбранными жанрами
                foreach (var item in GenresListBox.SelectedItems)
                {
                    var genre = (Genre)item;
                    _context.BookGenres.Add(new BookGenre
                    {
                        BookId = _currentBook.Id,
                        GenreId = genre.Id
                    });
                }

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}