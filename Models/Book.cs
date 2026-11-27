namespace BibliothequeITBS.Models;

public sealed class Book
{
    public long Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Isbn { get; set; } = "";
    public int Copies { get; set; }
    public long CategoryId { get; set; }
}