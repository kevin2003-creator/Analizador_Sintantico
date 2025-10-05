using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SportGoApi.Data;
using SportGoApi.Models;
using SportGoApi.Models.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SportGoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SportGoDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(SportGoDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // ==========================================================
        //  POST: /api/auth/register
        // ==========================================================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (await _context.Usuarios.AnyAsync(u => u.UsuarioNombre == request.Usuario))
                return BadRequest(new { message = "El usuario ya existe." });

            // ✅ Hash seguro
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var nuevoUsuario = new Usuario
            {
                UsuarioNombre = request.Usuario,
                PasswordHash = hashedPassword,
                Email = request.Email,
                NombreCompleto = request.NombreCompleto,
                Telefono = request.Telefono,
                Activo = true
            };

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuario registrado correctamente con cifrado seguro." });
        }

        // ==========================================================
        //  POST: /api/auth/login
        // ==========================================================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.UsuarioNombre == request.Usuario);

            if (user == null || !user.Activo)
                return Unauthorized(new { message = "Usuario o contraseña incorrectos" });

            // ✅ Verificar hash con BCrypt
            bool passwordOk = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!passwordOk)
                return Unauthorized(new { message = "Usuario o contraseña incorrectos" });

            // ✅ Generar token JWT
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.UsuarioNombre),
                    new Claim("Email", user.Email),
                    new Claim("NombreCompleto", user.NombreCompleto),
                    new Claim("UserId", user.Id.ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            string tokenString = tokenHandler.WriteToken(token);

// ✅ Registrar sesión (truncar token para cumplir con VARCHAR(255))
var sesion = new Sesion
{
    UsuarioId = user.Id,
    Token = tokenString.Length > 250 ? tokenString.Substring(0, 250) : tokenString,
    MetodoLogin = "password",
    FechaLogin = DateTime.UtcNow,
    Activa = true
};

_context.Sesiones.Add(sesion);
await _context.SaveChangesAsync();


            return Ok(new
            {
                token = tokenString,
                usuario = user.UsuarioNombre,
                email = user.Email,
                nombreCompleto = user.NombreCompleto,
                activo = user.Activo
            });
        }

        // ==========================================================
        //  POST: /api/auth/logout
        // ==========================================================
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromHeader(Name = "Authorization")] string authHeader)
        {
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return BadRequest(new { message = "Token no proporcionado." });

            string token = authHeader.Substring("Bearer ".Length).Trim();

            var sesion = await _context.Sesiones.FirstOrDefaultAsync(s => s.Token == token && s.Activa);
            if (sesion == null)
                return NotFound(new { message = "Sesión no encontrada o ya cerrada." });

            sesion.Activa = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Sesión cerrada correctamente." });
        }
    }
}
