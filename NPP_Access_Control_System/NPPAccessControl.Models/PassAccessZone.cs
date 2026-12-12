namespace NPPAccessControl.Models;

public class PassAccessZone
{
    public int PassId { get; set; }
    public int ZoneId { get; set; }

    public Pass Pass { get; set; } = null!;
    public AccessZone AccessZone { get; set; } = null!;
}