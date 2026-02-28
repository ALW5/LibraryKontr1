using System;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class WindowEditAuthor : Window
    {
        private LibraryContext _context;
        private Author _currentAuthor;
        private bool _isEditMode;

        public WindowEditAuthor(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            _isEditMode = false;
            _currentAuthor = new Author();
            TitleText.Text = "Добавление автора";
        }

        public WindowEditAuthor(LibraryContext context, Author author)
        {
            InitializeComponent();
            _context = context;
            _currentAuthor = author;
            _isEditMode = true;
            TitleText.Text = "Редактирование автора";
            
            FirstNameBox.Text = author.FirstName;
            LastNameBox.Text = author.LastName;
            CountryBox.Text = author.Country;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(FirstNameBox.Text) ||
                    string.IsNullOrWhiteSpace(LastNameBox.Text))
                {
                    MessageBox.Show("Заполните все поля!");
                    return;
                }

                _currentAuthor.FirstName = FirstNameBox.Text.Trim();
                _currentAuthor.LastName = LastNameBox.Text.Trim();
                _currentAuthor.Country = CountryBox.Text.Trim();

                if (!_isEditMode)
                {
                    _context.Authors.Add(_currentAuthor);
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