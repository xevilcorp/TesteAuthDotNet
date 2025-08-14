using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Teste.Models;

public class UserRegisterModel
{
    public required string Name { get; set; }
    [EmailAddress]
    public required string Email { get; set; }
    public required string Password { get; set; }
    public List<string> Roles { get; set; } = new List<string>();
}
