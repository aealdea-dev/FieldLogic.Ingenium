namespace FieldLogic.Shared.Models;

public class ToolRequirement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public string ToolName { get; set; } = string.Empty;
    
    
    // Procurement Logic
    public bool IsOwned { get; set; }
    public bool IsPurchased { get; set; }

    public Guid? InventoryItemId { get; set; }
    
    
    
    // Links for if the item is not owned
    
    
    public List<VendorSource> VendorSources { get; set; } = new();

}