using projectt.DTO;
using projectt.Models;

public interface IAuthService
{
    Task<string> Register(RegisterDTO registerDto); // שינוי כאן
    Task<UserDTO> Login(string email, string password);
}
