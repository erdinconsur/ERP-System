using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ErpApi.Models;
using ErpApi.Data;

namespace ErpApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ErpDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(ErpDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            // 1. Kullanıcıyı veritabanında ara (Rol bilgisiyle birlikte)
            var user = await _context.Kullanicilars
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.KullaniciAdi == loginDto.Username);

            if (user == null || user.AktifMi == false)
            {
                return Unauthorized(new { message = "Geçersiz kullanıcı adı veya şifre." });
            }

            // 2. Şifre kontrolü
            if (user.SifreOzeti != loginDto.Password)
            {
                return Unauthorized(new { message = "Geçersiz kullanıcı adı veya şifre." });
            }

            // 3. JWT Token üretimi
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtSecret = _configuration["JwtSettings:Secret"];
            if (string.IsNullOrEmpty(jwtSecret))
            {
                return StatusCode(500, new { message = "JWT Secret anahtarı bulunamadı." });
            }

            var key = Encoding.ASCII.GetBytes(jwtSecret);
            var roleName = user.Rol?.Ad ?? "Satis";

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.KullaniciAdi),
                    new Claim(ClaimTypes.Role, roleName)
                }),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["JwtSettings:ExpireMinutes"] ?? "60")),
                Issuer = _configuration["JwtSettings:Issuer"],
                Audience = _configuration["JwtSettings:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            // 4. Başarılı yanıt ve token dönüşü
            return Ok(new
            {
                Token = tokenString,
                Username = user.KullaniciAdi,
                Role = roleName,
                Message = "Giriş başarılı."
            });
        }
    }
}