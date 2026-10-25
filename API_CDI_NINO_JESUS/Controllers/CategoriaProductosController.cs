using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriaProductosController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public CategoriaProductosController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/CategoriaProductos
    [HttpGet]
    [Authorize(Policy = ApiPermissions.CategoriasVer)]
    public async Task<ActionResult<IEnumerable<CategoriaProducto>>> GetCategorias()
    {
        return await _context.CategoriaProductos
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/CategoriaProductos/1
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.CategoriasVer)]
    public async Task<ActionResult<CategoriaProducto>> GetCategoria(int id)
    {
        var categoria = await _context.CategoriaProductos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCategoria == id);

        if (categoria == null)
        {
            return NotFound(new
            {
                mensaje = "La categoría no fue encontrada."
            });
        }

        return categoria;
    }

    // POST: api/CategoriaProductos
    [HttpPost]
    [Authorize(Policy = ApiPermissions.CategoriasGestionar)]
    public async Task<ActionResult<CategoriaProducto>> PostCategoria(
        CategoriaProducto categoria)
    {
        _context.CategoriaProductos.Add(categoria);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetCategoria),
            new { id = categoria.IdCategoria },
            categoria
        );
    }

    // PUT: api/CategoriaProductos/1
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.CategoriasGestionar)]
    public async Task<IActionResult> PutCategoria(
        int id,
        CategoriaProducto categoria)
    {
        if (id != categoria.IdCategoria)
        {
            return BadRequest(new
            {
                mensaje = "El ID de la URL no coincide con el ID enviado."
            });
        }

        _context.Entry(categoria).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var existe = await _context.CategoriaProductos
                .AnyAsync(c => c.IdCategoria == id);

            if (!existe)
            {
                return NotFound(new
                {
                    mensaje = "La categoría no fue encontrada."
                });
            }

            throw;
        }

        return NoContent();
    }

    // DELETE: api/CategoriaProductos/1
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.CategoriasGestionar)]
    public async Task<IActionResult> DeleteCategoria(int id)
    {
        var categoria = await _context.CategoriaProductos
            .FirstOrDefaultAsync(c => c.IdCategoria == id);

        if (categoria == null)
        {
            return NotFound(new
            {
                mensaje = "La categoría no fue encontrada."
            });
        }

        _context.CategoriaProductos.Remove(categoria);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}