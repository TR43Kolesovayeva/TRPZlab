namespace NPPAccessControl.BusinessLogic.DTO;
 
public class PassDTO
{
    public int PassId { get; set; }
    public int PersonId { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidUntil { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<int> ZoneIds { get; set; } = new();
}
