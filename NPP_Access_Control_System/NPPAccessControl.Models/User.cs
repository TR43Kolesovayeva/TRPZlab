namespace NPPAccessControl.Models;

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    public ICollection<AccessRecord> AccessRecords { get; set; } = new List<AccessRecord>();
}