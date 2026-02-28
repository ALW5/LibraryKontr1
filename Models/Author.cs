using System.Collections.Generic;

namespace LibraryManagement.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Country { get; set; } = "";
        
        // Связь с книгами
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}