namespace RetailStoreApp.Domain.Entities;

public class Client
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public DateTime RegistrationDate { get; set; }

    // Navigation property
    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}