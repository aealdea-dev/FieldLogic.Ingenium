namespace FieldLogic.Shared.Models;

public class ProjectItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "ea";
    public string? Notes { get; set; }
    
    
    // Pricing logic for the Cost Optimization Engine
    public decimal EstimatedUnitCost { get; set; }
    public decimal? ActualPaidPrice { get; set; }
    
    // State Machine Logic


    public bool IsPurchased { get; set; }
    public DateTime DateAdded { get; set; } = DateTime.UtcNow;
    
    
    // Navigation property for multiple price links
    public List<VendorSource> VendorSources { get; set; } = new();
}
    
