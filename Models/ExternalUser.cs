namespace MiPrimerAPI.Models;

public class ExternalUser
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string First_Name { get; set; } = string.Empty;
    public string Last_Name { get; set; } = string.Empty;
    public string Avatar { get; set; } = string.Empty;
}
