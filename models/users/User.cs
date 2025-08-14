using System.Text.Json.Serialization;

namespace Teste.Models;

public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    [JsonIgnore]
    public string PasswordHash { get; set; } = "";
    public List<string> Roles { get; set; } = new List<string>();
}
