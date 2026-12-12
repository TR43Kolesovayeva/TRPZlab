namespace NPPAccessControl.Models;

public class AccessRecord
{
    public int RecordId { get; set; }
    public int PassId { get; set; }
    public int ZoneId { get; set; }
    public int UserId { get; set; }
    public DateTime EventTime { get; set; }
    public string EventType { get; set; } = string.Empty;

    public Pass Pass { get; set; } = null!;
    public AccessZone AccessZone { get; set; } = null!;
    public User User { get; set; } = null!;
}