using EFCore_04.Enums;

namespace EFCore_04.Models;

public class CustomerAccount
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } 

    public string AccountNumber { get; set; }
    public Account Account { get; set; }

    public OwnershipRole OwnershipType { get; set; }
    public DateTime OwnershipStartDate { get; set; }
    public AccountStatus AccountStatus { get; set; }
}