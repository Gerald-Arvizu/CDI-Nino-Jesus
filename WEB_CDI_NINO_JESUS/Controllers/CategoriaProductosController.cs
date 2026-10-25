using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class CategoriaProductosController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<CategoriaProductosController> _logger;

    public CategoriaProductosController(IHttpClientFactory httpClientFactory, ILogger<CategoriaProductosController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.CategoriasVer)]
    public async Task<IActionResult> Index(string? buscar, string? estado)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/CategoriaProductos");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar las categorías.");
                return View("~/Views/Inventario/Categorias.cshtml", new List<CategoriaProductoViewModel>());
            }
            var categories = await response.Content.ReadFromJsonAsync<List<CategoriaProductoViewModel>>() ?? [];
            if (User.HasPermission(WebPermissions.ProductosVer))
            {
                using var productResponse = await client.GetAsync("api/Productos");
                if (productResponse.IsSuccessStatusCode)
                {
                    var products = await productResponse.Content.ReadFromJsonAsync<List<ProductoViewModel>>() ?? [];
                    foreach (var category in categories)
                        category.TotalProductos = products.Count(p => p.IdCategoria == category.IdCategoria);
                }
                else ViewBag.Advertencia = "No se pudo cargar el total de productos por categoría.";
            }
            else
            {
                ViewBag.Advertencia = "Tu perfil no puede consultar productos; no se muestra su total por categoría.";
            }

            if (!string.IsNullOrWhiteSpace(buscar))
                categories = categories.Where(c => c.NombreCategoria.Contains(buscar, StringComparison.OrdinalIgnoreCase)).ToList();
            if (estado == "activa") categories = categories.Where(c => c.Activo).ToList();
            else if (estado == "inactiva") categories = categories.Where(c => !c.Activo).ToList();
            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;
            return View("~/Views/Inventario/Categorias.cshtml", categories.OrderBy(c => c.NombreCategoria).ToList());
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudieron consultar las categorías del inventario.");
            ViewBag.Error = "No se pudo conectar con el servicio de categorías.";
            return View("~/Views/Inventario/Categorias.cshtml", new List<CategoriaProductoViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.CategoriasVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/CategoriaProductos/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["InventarioError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar la categoría.");
                return RedirectToAction(nameof(Index));
            }
            var category = await response.Content.ReadFromJsonAsync<CategoriaProductoViewModel>();
            if (category is null) return NotFound();
            return View("~/Views/Inventario/CategoriaDetalle.cshtml", category);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo consultar la categoría {IdCategoria}.", id);
            TempData["InventarioError"] = "No se pudo conectar con el servicio de categorías.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.CategoriasGestionar)]
    public IActionResult Crear() => View("~/Views/Inventario/CategoriaFormulario.cshtml", new CategoriaProductoViewModel { Activo = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.CategoriasGestionar)]
    public async Task<IActionResult> Crear(CategoriaProductoViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                using var response = await _httpClientFactory.CreateClient("API").PostAsJsonAsync("api/CategoriaProductos", CreatePayload(model));
                if (response.IsSuccessStatusCode)
                {
                    var created = await response.Content.ReadFromJsonAsync<CategoriaProductoViewModel>();
                    TempData["InventarioExito"] = "La categoría se registró correctamente.";
                    return created is null ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Detalle), new { id = created.IdCategoria });
                }
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar la categoría."));
                _logger.LogWarning("La API rechazó el registro de categoría. HTTP {StatusCode}.", (int)response.StatusCode);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogError(ex, "No se pudo registrar la categoría {NombreCategoria}.", model.NombreCategoria);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }
        return View("~/Views/Inventario/CategoriaFormulario.cshtml", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.CategoriasGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/CategoriaProductos/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["InventarioError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar la categoría para editar.");
                return RedirectToAction(nameof(Index));
            }
            var model = await response.Content.ReadFromJsonAsync<CategoriaProductoViewModel>();
            return model is null ? NotFound() : View("~/Views/Inventario/CategoriaFormulario.cshtml", model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo cargar la categoría {IdCategoria} para editar.", id);
            TempData["InventarioError"] = "No se pudo conectar con el servicio de categorías.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.CategoriasGestionar)]
    public async Task<IActionResult> Editar(int id, CategoriaProductoViewModel model)
    {
        model.IdCategoria = id;
        if (ModelState.IsValid)
        {
            try
            {
                using var response = await _httpClientFactory.CreateClient("API").PutAsJsonAsync($"api/CategoriaProductos/{id}", UpdatePayload(model));
                if (response.IsSuccessStatusCode)
                {
                    TempData["InventarioExito"] = "La categoría se actualizó correctamente.";
                    return RedirectToAction(nameof(Detalle), new { id });
                }
                if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar la categoría."));
                _logger.LogWarning("La API rechazó la actualización de categoría {IdCategoria}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(ex, "No se pudo actualizar la categoría {IdCategoria}.", id);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }
        return View("~/Views/Inventario/CategoriaFormulario.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.CategoriasGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").DeleteAsync($"api/CategoriaProductos/{id}");
            if (response.IsSuccessStatusCode) TempData["InventarioExito"] = "La categoría se eliminó correctamente.";
            else if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            else
            {
                TempData["InventarioError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar la categoría. Puede tener productos asociados.");
                _logger.LogWarning("La API rechazó la eliminación de categoría {IdCategoria}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(ex, "No se pudo eliminar la categoría {IdCategoria}.", id);
            TempData["InventarioError"] = "No se pudo conectar con el servicio. La categoría no se eliminó desde la WEB.";
        }
        return RedirectToAction(nameof(Index));
    }

    private static object CreatePayload(CategoriaProductoViewModel model) => new
    {
        model.NombreCategoria, model.Descripcion, model.Activo
    };

    private static object UpdatePayload(CategoriaProductoViewModel model) => new
    {
        model.IdCategoria, model.NombreCategoria, model.Descripcion, model.Activo
    };
}
