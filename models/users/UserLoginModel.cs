using System.ComponentModel.DataAnnotations;

namespace Teste.Models;

public class UserLoginModel
{
    [EmailAddress]
    public required string Email { get; set; }
    public required string Password { get; set; }
}