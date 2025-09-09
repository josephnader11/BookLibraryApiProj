using System.Text.Json.Serialization;

namespace BookLibraryApiProj.Models
{
    public class Author
    {
            public int AuthorId { get; set; }   // Primary Key
            public string? Name { get; set; }    // Author Name

            // Navigation property (one author can have many books)
            [JsonIgnore]
            public List<Book>? Books { get; set; }
    }
}
