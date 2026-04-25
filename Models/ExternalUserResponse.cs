namespace MiPrimerAPI.Models;

public class ExternalUserResponse
{
    public int Page { get; set; }
    public int Per_Page { get; set; }
    public int Total { get; set; }
    public int Total_Pages { get; set; }
    public List<ExternalUser> Data { get; set; } = new();
}
