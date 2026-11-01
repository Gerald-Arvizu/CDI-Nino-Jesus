using API_CDI_NINO_JESUS.DTOs;
using API_CDI_NINO_JESUS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/matriculas/registro-integral")]
[Authorize]
public sealed class RegistroIntegralMatriculaController(
    RegistroIntegralMatriculaService service,
    IAuthorizationService authorization) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<ActionResult<RegistroIntegralMatriculaResponse>> Post(
        RegistroIntegralMatriculaRequest request, CancellationToken ct)
    {
        if (request.Nino.IdNino.HasValue == (request.Nino.Nuevo is not null))
            return BadRequest(new { mensaje = "Indique exactamente un niño existente o los datos de un niño nuevo." });

        var checks = new List<(bool Include, string Policy)>
        {
            (request.Nino.IdNino.HasValue, ApiPermissions.NinosVer),
            (request.Nino.Nuevo is not null, ApiPermissions.NinosGestionar),
            (request.Responsables.Count > 0, ApiPermissions.ResponsablesGestionar),
            (request.Familiares.Count > 0, ApiPermissions.FamiliaresGestionar),
            (request.ContactosEmergencia.Count > 0, ApiPermissions.ContactosEmergenciaGestionar),
            (request.PersonasAutorizadas.Count > 0, ApiPermissions.RetirosGestionar),
            (request.Salud is not null, ApiPermissions.SaludGestionar),
            (request.Habitos is not null, ApiPermissions.HabitosGestionar),
            (request.DosisVacunas.Count > 0, ApiPermissions.VacunasGestionar),
            (request.Documentos.Count > 0, ApiPermissions.DocumentosGestionar),
            (request.Casa is not null, ApiPermissions.NinosGestionar)
        };
        foreach (var check in checks.Where(x => x.Include))
            if (!(await authorization.AuthorizeAsync(User, check.Policy)).Succeeded)
                return Forbid();

        try
        {
            var result = await service.RegistrarAsync(request, ct);
            return Created($"/api/Matriculas/{result.IdMatricula}", result);
        }
        catch (RegistroIntegralException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo completar el registro por una restricción de datos. No se guardaron cambios." });
        }
    }
}
