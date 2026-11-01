using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using API_CDI_NINO_JESUS;
using API_CDI_NINO_JESUS.Services;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;
    private readonly PasswordHasher<Usuario> _passwordHasher;

    public UsuariosController(CdiNinoJesusContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    // GET: api/Usuarios
    [HttpGet]
    [Authorize(Policy = ApiPermissions.UsuariosVer)]
    public async Task<ActionResult<IEnumerable<object>>> GetUsuarios()
    {
        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .Select(u => new
            {
                u.IdUsuario,
                u.Nombre,
                u.Apellido,
                u.Usuario1,
                u.Correo,
                u.Activo,
                u.IdRol
            })
            .ToListAsync();

        return Ok(usuarios);
    }

    // GET: api/Usuarios/1
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.UsuariosVer)]
    public async Task<ActionResult<object>> GetUsuario(int id)
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.IdUsuario == id)
            .Select(u => new
            {
                u.IdUsuario,
                u.Nombre,
                u.Apellido,
                u.Usuario1,
                u.Correo,
                u.Activo,
                u.IdRol
            })
            .FirstOrDefaultAsync();

        if (usuario == null)
        {
            return NotFound(new
            {
                mensaje = "Usuario no encontrado."
            });
        }

        return Ok(usuario);
    }

    // POST: api/Usuarios
    [HttpPost]
    [Authorize(Policy = ApiPermissions.UsuariosCrear)]
    public async Task<ActionResult<object>> PostUsuario(
        UsuarioCreateDto dto)
    {
        // Verificar que el rol exista
        var rolExiste = await _context.Roles
            .AnyAsync(r => r.IdRol == dto.IdRol);

        if (!rolExiste)
        {
            return BadRequest(new
            {
                mensaje = "El rol indicado no existe."
            });
        }

        // Verificar que el nombre de usuario no esté registrado
        var usuarioExiste = await _context.Usuarios
            .AnyAsync(u => u.Usuario1 == dto.Usuario1);

        if (usuarioExiste)
        {
            return Conflict(new
            {
                mensaje = "El nombre de usuario ya está registrado."
            });
        }

        var usuario = new Usuario
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Usuario1 = dto.Usuario1,
            Correo = dto.Correo,
            Activo = dto.Activo,
            IdRol = dto.IdRol
        };

        // Generar hash seguro de la contraseña
        usuario.Contrasena = _passwordHasher.HashPassword(
            usuario,
            dto.Contrasena
        );

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetUsuario),
            new { id = usuario.IdUsuario },
            new
            {
                usuario.IdUsuario,
                usuario.Nombre,
                usuario.Apellido,
                usuario.Usuario1,
                usuario.Correo,
                usuario.Activo,
                usuario.IdRol
            }
        );
    }

    // PUT: api/Usuarios/1
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.UsuariosEditar)]
    public async Task<IActionResult> PutUsuario(
        int id,
        UsuarioCreateDto dto)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.IdRolNavigation).ThenInclude(r => r.IdPermisos)
            .Include(u => u.UsuarioPermisos).ThenInclude(up => up.Permiso)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound(new
            {
                mensaje = "Usuario no encontrado."
            });
        }

        // Verificar que el rol exista
        var rol = await _context.Roles.Include(r => r.IdPermisos)
            .FirstOrDefaultAsync(r => r.IdRol == dto.IdRol);
        if (rol is null)
        {
            return BadRequest(new
            {
                mensaje = "El rol indicado no existe."
            });
        }

        if (dto.IdRol != usuario.IdRol || (usuario.Activo && !dto.Activo))
        {
            if (dto.IdRol != usuario.IdRol && !User.HasClaim(ApiPermissions.ClaimType, ApiPermissions.RolesGestionar)) return Forbid();
            var nextPermissions = rol.IdPermisos.Select(p => p.NombrePermiso).ToHashSet(StringComparer.Ordinal);
            foreach (var direct in usuario.UsuarioPermisos)
            {
                if (direct.Permitido) nextPermissions.Add(direct.Permiso.NombrePermiso);
                else nextPermissions.Remove(direct.Permiso.NombrePermiso);
            }
            var currentIsAdmin = SecurityAdminRules.IsFunctionalAdministrator(usuario);
            var nextIsAdmin = SecurityAdminRules.IsFunctionalAdministrator(nextPermissions);
            var callerIsTarget = int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var callerId) && callerId == id;
            if (currentIsAdmin && callerIsTarget && (!nextIsAdmin || !dto.Activo))
                return Conflict(new { mensaje = "No puedes quitarte tu propio acceso administrativo." });
            if (currentIsAdmin && (!nextIsAdmin || !dto.Activo) && !await SecurityAdminRules.HasOtherActiveAdministratorAsync(_context, id))
                return Conflict(new { mensaje = "No se puede retirar el acceso al último administrador funcional." });
        }

        // Verificar que el nombre de usuario no esté utilizado
        // por otro usuario
        var usuarioExiste = await _context.Usuarios
            .AnyAsync(u =>
                u.Usuario1 == dto.Usuario1 &&
                u.IdUsuario != id);

        if (usuarioExiste)
        {
            return Conflict(new
            {
                mensaje = "El nombre de usuario ya está registrado."
            });
        }

        usuario.Nombre = dto.Nombre;
        usuario.Apellido = dto.Apellido;
        usuario.Usuario1 = dto.Usuario1;
        usuario.Correo = dto.Correo;
        usuario.Activo = dto.Activo;
        usuario.IdRol = dto.IdRol;

        // Actualizar la contraseña utilizando hash seguro
        usuario.Contrasena = _passwordHasher.HashPassword(
            usuario,
            dto.Contrasena
        );

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Usuarios/1
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.UsuariosEliminar)]
    public async Task<IActionResult> DeleteUsuario(int id)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.IdRolNavigation).ThenInclude(r => r.IdPermisos)
            .Include(u => u.UsuarioPermisos).ThenInclude(up => up.Permiso)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound(new
            {
                mensaje = "Usuario no encontrado."
            });
        }

        if (usuario.Activo && SecurityAdminRules.IsFunctionalAdministrator(usuario))
        {
            var callerIsTarget = int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var callerId) && callerId == id;
            if (callerIsTarget)
                return Conflict(new { mensaje = "No puedes eliminar tu propia cuenta administradora desde esta sesión." });
            if (!await SecurityAdminRules.HasOtherActiveAdministratorAsync(_context, id))
                return Conflict(new { mensaje = "No se puede eliminar al último administrador funcional." });
        }

        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
