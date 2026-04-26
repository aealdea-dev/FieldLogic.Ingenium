using System;



namespace Ingenium.Core.Models;

public class Source
{
    public Guid Id { get; set; } = new Guid();
    public string Description { get; set; } = string.Empty;
    public string? Url  { get; set; }
    
    // Foreign Key to the parent IngelligenceNode
    public Guid IntelligenceNodeId { get; set; } 
    
    
}