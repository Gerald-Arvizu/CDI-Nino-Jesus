using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ColoresController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public ColoresController(CdiNinoJesusContext context) => _context = context;

    [HttpGet]
    [Authorize(Policy = ApiPermissions.ProductosVer)]
    public async Task<ActionResult<IEnumerable<Color>>> GetColores() =>
        await _context.Colors.AsNoTracking().OrderBy(c => c.NombreColor).ToListAsync();

    [HttpGet("{id:int}")]
    [Authorize(Policy = ApiPermissions.ProductosVer)]
    public async Task<ActionResult<Color>> GetColor(int id)
    {
        var color = await _context.Colors.AsNoTracking().FirstOrDefaultAsync(c => c.IdColor == id);
        return color is null ? NotFound(new { mensaje = "Color no encontrado." }) : color;
    }

    [HttpPost]
    [Authorize(Policy = ApiPermissions.ProductosGestionar)]
    public async Task<ActionResult<Color>> PostColor(ColorCreateDto dto)
    {
        var name = dto.NombreColor.Trim();
        var normalizedName = name.ToLowerInvariant();
        if (await _context.Colors.AnyAsync(c => c.NombreColor.ToLower() == normalizedName))
            return Conflict(new { mensaje = "Ya existe un color con ese nombre." });

        var color = new Color { NombreColor = name, CodigoHex = NormalizeHex(dto.CodigoHex), Activo = dto.Activo };
        _context.Colors.Add(color);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict(new { mensaje = "Ya existe un color con ese nombre." });
        }

        return CreatedAtAction(nameof(GetColor), new { id = color.IdColor }, color);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = ApiPermissions.ProductosGestionar)]
    public async Task<IActionResult> PutColor(int id, ColorCreateDto dto)
    {
        var color = await _context.Colors.FirstOrDefaultAsync(c => c.IdColor == id);
        if (color is null) return NotFound(new { mensaje = "Color no encontrado." });

        var name = dto.NombreColor.Trim();
        var normalizedName = name.ToLowerInvariant();
        if (await _context.Colors.AnyAsync(c => c.IdColor != id && c.NombreColor.ToLower() == normalizedName))
            return Conflict(new { mensaje = "Ya existe otro color con ese nombre." });

        color.NombreColor = name;
        color.CodigoHex = NormalizeHex(dto.CodigoHex);
        color.Activo = dto.Activo;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict(new { mensaje = "Ya existe otro color con ese nombre." });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = ApiPermissions.ProductosGestionar)]
    public async Task<IActionResult> DeleteColor(int id)
    {
        var color = await _context.Colors.FirstOrDefaultAsync(c => c.IdColor == id);
        if (color is null) return NotFound(new { mensaje = "Color no encontrado." });
        if (await _context.Productos.AnyAsync(p => p.IdColors.Any(c => c.IdColor == id)))
            return Conflict(new { mensaje = "No se puede eliminar un color asociado a productos; desactívelo para conservar sus relaciones." });

        _context.Colors.Remove(color);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private static string? NormalizeHex(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();

    private static bool IsUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
