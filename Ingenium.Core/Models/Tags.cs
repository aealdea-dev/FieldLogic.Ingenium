using System;
using System.Collections.Generic;
using Ingenium.Core.Models;


namespace Ingenium.Core.Models;


public class Tag
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } =  string.Empty;
    
    // Navigation property for the relationship to Nodes
    public List<IntelligenceNode> Nodes { get; set; } = new();
}