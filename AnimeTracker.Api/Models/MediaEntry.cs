namespace AnimeTracker.Api.Models;

public class MediaEntry
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public string MediaType { get; set; } = "ANIME";
    
    
    // Relational 
    public int StatusId { get; set; }
    public MediaStatus? Status { get; set; }
}