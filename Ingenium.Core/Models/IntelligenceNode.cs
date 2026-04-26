using Pgvector;
namespace Ingenium.Core.Models;

public enum ParaCategory
{
    Project,
    Area,
    Resource,
    Archive
}


public class IntelligenceNode
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    // Fixed warning: ensures State is never null
    public required string State { get; set; } = "[RAW]";
    
    public Dictionary<string, string> Metadata { get; set; } = new();
    
    // public float[]? Embedding { get; set; }
    public Vector? Embedding { get; set; }
    
   


    public ParaCategory Category { get; set; } = ParaCategory.Resource;
    
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Tag> Tags { get; set; } = new();
}