namespace NPPAccessControl.Models;

public class Pass
{
    public int PassId { get; set; }
    public int PersonId { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidUntil { get; set; }
    public string Status { get; set; } = string.Empty;

    public Person Person { get; set; } = null!;

    public ICollection<PassAccessZone> PassAccessZones { get; set; } = new List<PassAccessZone>();
    public ICollection<AccessRecord> AccessRecords { get; set; } = new List<AccessRecord>();
}