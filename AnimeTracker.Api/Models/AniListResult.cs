namespace AnimeTracker.Api.Models;

public class AniListResult
{
 public int Id { get; set; }
 public AniListTitle Title { get; set; }
 public string? Status { get; set; }
 public string? Description { get; set; }
}


public class AniListTitle
{
 public string? Romaji { get; set; }
 public string? English { get; set; }
}