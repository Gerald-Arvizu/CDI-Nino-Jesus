using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Security;

namespace WEB_CDI_NINO_JESUS.Controllers;

[Authorize]
public sealed class InventarioController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var canView = User.HasAnyPermission(new[]
        {
            WebPermissions.ProductosVer,
            WebPermissions.CategoriasVer,
            WebPermissions.MovimientosInventarioVer
        });
        return canView ? View() : Forbid();
    }
}
