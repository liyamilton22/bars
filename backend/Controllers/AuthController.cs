using backend.Auth;
using backend.Data;
using backend.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtTokenService _tokens;
    private readonly IPasswordHasher<backend.Models.User> _hasher;

    public AuthController(AppDbContext db, JwtTokenService tokens,
        IPasswordHasher<backend.Models.User> hasher)
    {
        _db = db;
        _tokens = tokens;
        _hasher = hasher;
    }

    [HttpPost("login")]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Login) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { error = "Логин и пароль обязательны" });
        }

        var user = _db.Users.FirstOrDefault(u => u.Login == request.Login);
        if (user is null)
        {
            return Unauthorized(new { error = "Неверный логин или пароль" });
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { error = "Неверный логин или пароль" });
        }

        var token = _tokens.CreateToken(user);
        return Ok(new LoginResponse
        {
            Token = token,
            Login = user.Login,
            Role = user.Role
        });
    }
}