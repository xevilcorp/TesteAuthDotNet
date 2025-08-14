using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Teste.Data;
using Teste.Models;
using Teste.Services;

namespace Teste.Controllers;

public class UserController : Controller
{
    private readonly AppDbContext _dbcontext;
    private readonly ILogger<UserController> _logger;
    private readonly SecurityService _securityService;

    public UserController(AppDbContext dbcontext, ILogger<UserController> logger, SecurityService securityService)
    {
        _dbcontext = dbcontext;
        _logger = logger;
        _securityService = securityService;
    }

    [HttpPost("api/user/create")]
    [AllowAnonymous]
    public async Task<IActionResult> CreateUser([FromBody] UserRegisterModel registerUserModel)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var user = new User()
        {
            Email = registerUserModel.Email,
            Name = registerUserModel.Name,
            PasswordHash =  _securityService.HashPassword(registerUserModel.Password),
            Roles = registerUserModel.Roles
        };

        await _dbcontext.Users.AddAsync(user);
        await _dbcontext.SaveChangesAsync();
        _logger.LogInformation($"Saved user: {user.Name}");
        return new JsonResult(user);
    }
}