using System;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class WindowEditGenres : Window
    {
        private LibraryContext _context;
        private Genre _currentGenre;
        private bool _isEditMode;

        // Для добавления
        public WindowEditGenres(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            _isEditMode = false;
            _currentGenre = new Genre();
            TitleText.Text = "Добавление жанра";
        }

        // Для редактирования
        public WindowEditGenres(LibraryContext context, Genre genre)
        {
            InitializeComponent();
            _context = context;
            _currentGenre = genre;
            _isEditMode = true;
            TitleText.Text = "Редактирование жанра";
            
            // Загружаем данные
            NameBox.Text = genre.Name;
            DescriptionBox.Text = genre.Description;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show("Введите название жанра!");
                    return;
                }

                // Заполняем данные
                _currentGenre.Name = NameBox.Text.Trim();
                _currentGenre.Description = DescriptionBox.Text?.Trim() ?? "";

                if (!_isEditMode)
                {
                    _context.Genres.Add(_currentGenre);
                }

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}