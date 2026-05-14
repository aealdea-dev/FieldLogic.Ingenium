namespace FieldLogic.Shared.Models;

public class VendorSource
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectItemId { get; set; }

    public string VendorName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    
    
    // This is updated by the Python Sidecar
    public decimal ScrapedPrice { get; set; }
    public DateTime LastScrapedDate { get; set; }
}