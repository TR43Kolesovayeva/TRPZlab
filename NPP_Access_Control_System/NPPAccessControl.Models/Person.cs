namespace NPPAccessControl.Models;

public class Person
{
    public int PersonId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PersonType { get; set; } = string.Empty;

    public ICollection<Pass> Passes { get; set; } = new List<Pass>();
}