namespace NPPAccessControl.BusinessLogic.DTO;
 
public class CreatePassDTO
{
    public int PersonId { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidUntil { get; set; }
    public List<int> ZoneIds { get; set; } = new();
}
