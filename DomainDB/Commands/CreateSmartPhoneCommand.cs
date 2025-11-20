namespace DomainDB.Commands;

public class CreateSmartPhoneCommand
{
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public int Rom { get; set; }
    public int Ram { get; set; }
}
