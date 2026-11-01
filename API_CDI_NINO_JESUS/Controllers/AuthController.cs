using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;
    private readonly PasswordHasher<Usuario> _passwordHasher;
    private readonly IConfiguration _configuration;

    public AuthController(
        CdiNinoJesusContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    // POST: api/Auth/login
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        // Buscar usuario por nombre de usuario
        var usuario = await _context.Usuarios
            .Include(u => u.IdRolNavigation)
                .ThenInclude(r => r.IdPermisos)
            .Include(u => u.UsuarioPermisos)
                .ThenInclude(up => up.Permiso)
            .FirstOrDefaultAsync(u => u.Usuario1 == dto.Usuario);

        if (usuario == null)
        {
            return Unauthorized(new
            {
                mensaje = "Usuario o contraseña incorrectos."
            });
        }

        // Verificar si el usuario está activo
        if (!usuario.Activo)
        {
            return Unauthorized(new
            {
                mensaje = "El usuario está inactivo."
            });
        }

        // Verificar contraseña
        var resultado = _passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.Contrasena,
            dto.Contrasena
        );

        if (resultado == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new
            {
                mensaje = "Usuario o contraseña incorrectos."
            });
        }

        // Obtener rol
        var rol = usuario.IdRolNavigation;

        // Obtener permisos
        var permisosEfectivos = rol.IdPermisos.Select(p => p.NombrePermiso).ToHashSet(StringComparer.Ordinal);
        foreach (var overridePermission in usuario.UsuarioPermisos)
        {
            if (overridePermission.Permitido) permisosEfectivos.Add(overridePermission.Permiso.NombrePermiso);
            else permisosEfectivos.Remove(overridePermission.Permiso.NombrePermiso);
        }
        var permisos = permisosEfectivos.OrderBy(p => p, StringComparer.Ordinal).ToList();

        // Crear claims
        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                usuario.IdUsuario.ToString()
            ),

            new Claim(
                ClaimTypes.Name,
                usuario.Usuario1
            ),

            new Claim(
                ClaimTypes.Role,
                rol.NombreRol
            )
        };

        // Agregar permisos como claims
        foreach (var permiso in permisos)
        {
            claims.Add(
                new Claim("permiso", permiso)
            );
        }

        // Obtener configuración JWT
        var clave = _configuration["Jwt:Key"];

        if (string.IsNullOrWhiteSpace(clave))
        {
            return StatusCode(500, new
            {
                mensaje = "La configuración de JWT no está definida."
            });
        }

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(clave)
        );

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256
        );

        // Crear token
        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return Ok(new
        {
            mensaje = "Inicio de sesión exitoso.",
            token = tokenString,
            usuario = new
            {
                usuario.IdUsuario,
                usuario.Nombre,
                usuario.Apellido,
                usuario.Usuario1,
                usuario.Correo,
                rol = rol.NombreRol,
                permisos
            }
        });
    }

    [HttpGet("permisos-actuales")]
    [Authorize]
    public IActionResult PermisosActuales() => Ok(new
    {
        idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier),
        usuario = User.FindFirstValue(ClaimTypes.Name),
        rol = User.FindFirstValue(ClaimTypes.Role),
        permisos = User.FindAll("permiso").Select(claim => claim.Value).Distinct().OrderBy(value => value).ToList()
    });
}
