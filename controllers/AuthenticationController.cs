using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Teste.Data;
using Teste.Models;
using Teste.Services;

namespace Teste.Controllers;

public class AuthenticationController : Controller
{
    private readonly AppDbContext _context;
    private readonly SecurityService _securityService;


    public AuthenticationController(AppDbContext context, SecurityService securityService)
    {
        _context = context;
        _securityService = securityService;
    }

    [HttpPost("api/user/login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] UserLoginModel loginModel)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginModel.Email);
        if (user == null) return Unauthorized("Credenciais inválidas");

        bool senhaValida = BCrypt.Net.BCrypt.Verify(loginModel.Password, user.PasswordHash);
        if (!senhaValida) return Unauthorized("Credenciais inválidas");

        //user claims
        var claims = new List<Claim>();
        foreach (string role in user.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var token = _securityService.GenerateToken(claims);
        return Ok(new { token });
    }
}