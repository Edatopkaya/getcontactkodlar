namespace CetContact.Models;
using SQLite;

[Table("Contact")]
public class PhoneContact
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(100)]
    public string? Name { get; set; }

    public string? PhoneNumber { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }

    [Ignore]
    public List<string> PhoneNumbersList
    {
        get => string.IsNullOrWhiteSpace(PhoneNumber)
            ? new List<string>()
            : PhoneNumber.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim()).ToList();
        set => PhoneNumber = (value != null && value.Count > 0)
            ? string.Join(",", value)
            : string.Empty;
    }

    [Ignore]
    public string PhonesDisplay => PhoneNumbersList.Count > 0
        ? string.Join(", ", PhoneNumbersList)
        : "Numara yok";
}