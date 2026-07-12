using Microsoft.AspNetCore.Mvc;
using projectt.BLL.Interfaces;
using projectt.DTO;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDTO registerDto)
    {
        var result = await _authService.Register(registerDto);

        if (result == "User already exists")
            return BadRequest(new { message = result });

        return Ok(new { message = "User registered successfully" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO loginDto) // כדאי ליצור DTO קטן רק לאימייל וסיסמה
    {
        var user = await _authService.Login(loginDto.Email, loginDto.Password);
        if (user == null) return BadRequest("Invalid email or password");
        return Ok(user);
    }
}