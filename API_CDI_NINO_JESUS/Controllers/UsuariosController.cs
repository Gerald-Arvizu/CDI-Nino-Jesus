using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public UsuariosController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Usuarios
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
    {
        return await _context.Usuarios
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Usuarios/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Usuario>> GetUsuario(int id)
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound(new
            {
                mensaje = "Usuario no encontrado."
            });
        }

        return usuario;
    }

    // POST: api/Usuarios
    [HttpPost]
    public async Task<ActionResult<Usuario>> PostUsuario(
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

        var usuario = new Usuario
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Usuario1 = dto.Usuario1,
            Contrasena = dto.Contrasena,
            Correo = dto.Correo,
            Activo = dto.Activo,
            IdRol = dto.IdRol
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetUsuario),
            new { id = usuario.IdUsuario },
            usuario
        );
    }

    // PUT: api/Usuarios/1
    [HttpPut("{id}")]
    public async Task<IActionResult> PutUsuario(
        int id,
        UsuarioCreateDto dto)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound(new
            {
                mensaje = "Usuario no encontrado."
            });
        }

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

        usuario.Nombre = dto.Nombre;
        usuario.Apellido = dto.Apellido;
        usuario.Usuario1 = dto.Usuario1;
        usuario.Contrasena = dto.Contrasena;
        usuario.Correo = dto.Correo;
        usuario.Activo = dto.Activo;
        usuario.IdRol = dto.IdRol;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Usuarios/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUsuario(int id)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound(new
            {
                mensaje = "Usuario no encontrado."
            });
        }

        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}