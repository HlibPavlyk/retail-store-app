namespace RetailStoreApp.Application.Models;

public class RecentClientModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime LastPurchaseDate { get; set; }
}
