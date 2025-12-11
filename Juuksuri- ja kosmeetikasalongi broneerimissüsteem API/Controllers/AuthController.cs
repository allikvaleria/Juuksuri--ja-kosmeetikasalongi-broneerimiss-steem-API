using BCrypt.Net;
using Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Data;
using Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. REGISTREERIMINE (клиента)
        [HttpPost("register")]
        public async Task<ActionResult> Register(Register dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest("E-post on juba kasutusel");

            var user = new User
            {
                Nimi = dto.Nimi,
                Email = dto.Email,
                Telefoninumber = dto.Telefoninumber,
                Parool = BCrypt.Net.BCrypt.HashPassword(dto.Parool),
                IsAdmin = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Registreerimine õnnestus" });
        }

        // 2. LOGIN + JWT TOKEN
        [HttpPost("login")]
        public async Task<ActionResult> Login(Login dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                return Unauthorized("Vale e-post või parool");

            bool passwordCorrect = BCrypt.Net.BCrypt.Verify(dto.Parool, user.Parool);

            if (!passwordCorrect)
                return Unauthorized("Vale e-post või parool");

            // Claims (данные, которые пойдут в токен)
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Nimi),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User"),
                new Claim("UserId", user.Id.ToString())
            };

            // Создаём ключ
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("YourSuperSecretKey1234567890123456!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Генерация токена
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(5),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                name = user.Nimi,
                role = user.IsAdmin ? "Admin" : "User"
            });
        }
    }
}
