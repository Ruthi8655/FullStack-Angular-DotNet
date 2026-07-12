using Microsoft.IdentityModel.Tokens;
using projectt.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace projectt.BLL
{
    public class JWT
    {
        // המפתח חייב להיות זהה בדיוק למה שכתוב ב-Program.cs
        private readonly string _secretKey = "ThisIsMyVerySecretKey12345678901234567890";

        public string CreateToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_secretKey); // שימוש ב-UTF8

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role ?? "User"),
                    new Claim("id", user.Id.ToString()) // הוספתי את זה כדי שה-Frontend יזהה את ה-ID
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                // הגדרת ה-Issuer וה-Audience כאן כדי שהשרת יסכים לקבל את הטוקן
                Issuer = "projectt",
                Audience = "projectt_users",
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}