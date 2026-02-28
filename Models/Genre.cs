using System.Collections.Generic;

namespace LibraryManagement.Models
{
    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        
        // Жанр может быть у нескольких книг
        public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
    }
}