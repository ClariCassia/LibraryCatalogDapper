namespace LibraryCatalogDapper.DTOs;

public class BookRequestDTO
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
}