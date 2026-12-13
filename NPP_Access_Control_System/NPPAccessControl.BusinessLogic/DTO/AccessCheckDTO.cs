namespace NPPAccessControl.BusinessLogic.DTO;

public class AccessCheckDTO
{
    public int PassId { get; set; }
    public int ZoneId { get; set; }
    public bool IsAllowed { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime EventTime { get; set; }
}