using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Services;
using WEB_CDI_NINO_JESUS.Security;

namespace WEB_CDI_NINO_JESUS.Controllers;

[Authorize]
public sealed class InventarioController : Controller
{
    private readonly IHttpClientFactory _clients;
    public InventarioController(IHttpClientFactory clients) => _clients = clients;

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

    [HttpGet]
    [Authorize(Policy = WebPermissions.ProductosVer)]
    public async Task<IActionResult> Stock(string? buscar, int? idCategoria, int? idColor)
    {
        var client = _clients.CreateClient("API");
        try
        {
            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(buscar)) query.Add($"buscar={Uri.EscapeDataString(buscar)}");
            if (idCategoria.HasValue) query.Add($"idCategoria={idCategoria}");
            if (idColor.HasValue) query.Add($"idColor={idColor}");
            using var response = await client.GetAsync("api/Productos/stock" + (query.Count == 0 ? "" : "?" + string.Join("&", query)));
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo calcular el stock desde los movimientos.");
                return View("~/Views/Inventario/Stock.cshtml", new List<StockInventarioViewModel>());
            }
            var rows = await response.Content.ReadFromJsonAsync<List<StockInventarioViewModel>>() ?? [];
            using var cats = await client.GetAsync("api/CategoriaProductos");
            ViewBag.Categorias = cats.IsSuccessStatusCode ? await cats.Content.ReadFromJsonAsync<List<CategoriaProductoViewModel>>() ?? [] : [];
            using var colors = await client.GetAsync("api/Colores");
            ViewBag.Colores = colors.IsSuccessStatusCode ? await colors.Content.ReadFromJsonAsync<List<ColorInventarioViewModel>>() ?? [] : [];
            ViewBag.Buscar = buscar; ViewBag.IdCategoria = idCategoria; ViewBag.IdColor = idColor;
            return View("~/Views/Inventario/Stock.cshtml", rows);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            ViewBag.Error = "No se pudo conectar con la API. No se muestran cantidades estimadas.";
            return View("~/Views/Inventario/Stock.cshtml", new List<StockInventarioViewModel>());
        }
    }
}
