using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class PersonasController(CdiNinoJesusContext db, IAuthorizationService authorization) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PersonaBusquedaResponse>>> Buscar([FromQuery] string? termino, CancellationToken ct)
    {
        var allowed = false;
        foreach (var policy in new[] { ApiPermissions.NinosVer, ApiPermissions.ResponsablesVer, ApiPermissions.FamiliaresVer, ApiPermissions.ContactosEmergenciaVer, ApiPermissions.RetirosVer })
            if ((await authorization.AuthorizeAsync(User, policy)).Succeeded) { allowed = true; break; }
        if (!allowed) return Forbid();
        var q = db.Personas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(termino))
        {
            var text = termino.Trim();
            q = q.Where(p => EF.Functions.ILike(p.Nombres, $"%{text}%") || EF.Functions.ILike(p.Apellidos, $"%{text}%") ||
                              (p.NumeroDocumento != null && EF.Functions.ILike(p.NumeroDocumento, $"%{text}%")));
        }
        var records = await q.OrderBy(p => p.Apellidos).ThenBy(p => p.Nombres).Take(50)
            .Select(p => new { p.IdPersona, p.Nombres, p.Apellidos, p.NumeroDocumento })
            .ToListAsync(ct);
        var items = records.Select(p => new PersonaBusquedaResponse(p.IdPersona, p.Nombres, p.Apellidos,
            string.IsNullOrEmpty(p.NumeroDocumento) ? null : "••••" + p.NumeroDocumento[^Math.Min(4, p.NumeroDocumento.Length)..])).ToList();
        return Ok(items);
    }
}

public sealed record PersonaBusquedaResponse(int IdPersona, string Nombres, string Apellidos, string? DocumentoEnmascarado);
