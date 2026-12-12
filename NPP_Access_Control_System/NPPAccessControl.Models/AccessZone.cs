namespace NPPAccessControl.Models;

public class AccessZone
{
    public int ZoneId { get; set; }
    public string ZoneName { get; set; } = string.Empty;

    public ICollection<PassAccessZone> PassAccessZones { get; set; } = new List<PassAccessZone>();
    public ICollection<AccessRecord> AccessRecords { get; set; } = new List<AccessRecord>();
}