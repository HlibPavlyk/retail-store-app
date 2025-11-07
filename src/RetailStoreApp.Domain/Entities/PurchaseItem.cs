namespace RetailStoreApp.Domain.Entities;

public class PurchaseItem
{
    public int Id { get; set; }

    // Foreign keys
    public int PurchaseId { get; set; }
    public int ProductId { get; set; }

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    // Navigation properties
    public Purchase Purchase { get; set; } = null!;
    public Product Product { get; set; } = null!;
}