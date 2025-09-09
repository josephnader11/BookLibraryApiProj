using System.Text.Json.Serialization;

namespace BookLibraryApiProj.Models
{
    public class Book
    {
        public int Id { get; set; }         // Primary Key
        public string? Title { get; set; }   // Book Title
        public int? Year { get; set; }       // Published Year

        // Foreign key for BookCategory
        public int? BookCategoryId { get; set; }
        public BookCategory? BookCategory { get; set; }
        // Foreign key for Author
        public int? AuthorId { get; set; }
        [JsonIgnore]
        public Author? Author { get; set; }
        
    }
}
