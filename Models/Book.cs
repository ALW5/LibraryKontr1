using System.Collections.Generic;

namespace LibraryManagement.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int AuthorId { get; set; }
        public int PublishYear { get; set; }
        public string ISBN { get; set; } = "";
        public int QuantityInStock { get; set; }
        
        // Связи
        public Author Author { get; set; } = null!;
        
        // Книга может иметь несколько жанров
        public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
    }
}