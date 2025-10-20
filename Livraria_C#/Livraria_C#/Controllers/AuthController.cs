using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BibliotecaApi.Data;
using Microsoft.EntityFrameworkCore;

// CONTROLE E VALIDAÇÃO DE ACESSO
// ESTE CLASS GERA UM TOKEN AUTORIZAÇÃO DE ACESSO AS ROTAS PROTEGIDAS
namespace BibliotecaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public class LoginDto
        {
            public string LastName { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        [HttpPost("login")] //<- ROTA ESTA ABERTA PARA RECEBER O LOGIN
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.LastName == dto.LastName && u.Password == dto.Password);
            if (user == null) return Unauthorized(new { message = "Credenciais inválidas." });

            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpireMinutes"] ?? "120"));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.LastName),
                new Claim("userId", user.Id.ToString())
            };
            // LIBERAÇÃO DE UMA NOVA CHAVE JWT
            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token), expires = expires });
        }
    }
}
