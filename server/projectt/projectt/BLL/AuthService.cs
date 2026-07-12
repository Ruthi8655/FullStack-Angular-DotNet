using projectt.DTO;
using projectt.Models;
using projectt.DAL.Interface;
using projectt.BLL.Interfaces;

namespace projectt.BLL
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepo;
        private readonly JWT _jwtService;

        public AuthService(IAuthRepository authRepo, JWT jwtService)
        {
            _authRepo = authRepo;
            _jwtService = jwtService;
        }

        public async Task<string> Register(RegisterDTO registerDto)
        {
            var existingUser = await _authRepo.GetUserByEmail(registerDto.Email);
            if (existingUser != null) return "User already exists";

            var newUser = new User
            {
                Name = registerDto.Name,
                Email = registerDto.Email,
                Password = registerDto.Password,
                Role = "User"
            };

            return await _authRepo.AddUser(newUser);
        }

        public async Task<UserDTO?> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return null;

            var user = await _authRepo.GetUserByEmail(email.ToLower().Trim());

            if (user != null && user.Password.Trim() == password.Trim())
            {
                var token = _jwtService.CreateToken(user);

                return new UserDTO
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role,
                    Token = token
                };
            }
            return null;
        }
    }
}