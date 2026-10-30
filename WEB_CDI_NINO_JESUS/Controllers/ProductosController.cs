using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class ProductosController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ProductosController> _logger;

    public ProductosController(IHttpClientFactory httpClientFactory, ILogger<ProductosController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ProductosVer)]
    public async Task<IActionResult> Index(string? buscar, string? estado, int? idCategoria)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/Productos");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el inventario de productos.");
                return View("~/Views/Inventario/Productos.cshtml", new List<ProductoViewModel>());
            }

            var productos = await response.Content.ReadFromJsonAsync<List<ProductoViewModel>>() ?? [];
            if (User.HasPermission(WebPermissions.CategoriasVer))
            {
                using var categoryResponse = await client.GetAsync("api/CategoriaProductos");
                if (categoryResponse.IsSuccessStatusCode)
                {
                    var categories = await categoryResponse.Content.ReadFromJsonAsync<List<CategoriaProductoViewModel>>() ?? [];
                    var names = categories.ToDictionary(c => c.IdCategoria, c => c.NombreCategoria);
                    foreach (var product in productos)
                        product.NombreCategoria = names.GetValueOrDefault(product.IdCategoria);
                    ViewBag.Categorias = categories.OrderBy(c => c.NombreCategoria).ToList();
                }
                else
                {
                    ViewBag.Advertencia = await ApiResponseHelper.ErrorMessageAsync(categoryResponse, "No fue posible cargar los nombres de las categorías.");
                    ViewBag.Categorias = new List<CategoriaProductoViewModel>();
                }
            }
            else
            {
                ViewBag.Categorias = new List<CategoriaProductoViewModel>();
            }

            if (!string.IsNullOrWhiteSpace(buscar))
                productos = productos.Where(p => p.NombreProducto.Contains(buscar, StringComparison.OrdinalIgnoreCase) || p.Codigo.Contains(buscar, StringComparison.OrdinalIgnoreCase)).ToList();
            if (estado == "activo") productos = productos.Where(p => p.Activo).ToList();
            else if (estado == "inactivo") productos = productos.Where(p => !p.Activo).ToList();
            if (idCategoria.HasValue) productos = productos.Where(p => p.IdCategoria == idCategoria.Value).ToList();

            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;
            ViewBag.IdCategoria = idCategoria;
            return View("~/Views/Inventario/Productos.cshtml", productos.OrderBy(p => p.NombreProducto).ToList());
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo consultar los productos del inventario.");
            ViewBag.Error = "No se pudo conectar con el servicio de inventario.";
            return View("~/Views/Inventario/Productos.cshtml", new List<ProductoViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ProductosVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Productos/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["InventarioError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar el producto.");
                return RedirectToAction(nameof(Index));
            }

            var model = await response.Content.ReadFromJsonAsync<ProductoViewModel>();
            if (model is null) return NotFound();
            model.IdColores = model.IdColors.Select(c => c.IdColor).ToList();
            await CargarNombreCategoriaAsync(client, model);
            return View("~/Views/Inventario/ProductoDetalle.cshtml", model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo consultar el producto {IdProducto}.", id);
            TempData["InventarioError"] = "No se pudo conectar con el servicio de inventario.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ProductosGestionar)]
    public async Task<IActionResult> Crear()
    {
        var model = new ProductoViewModel();
        await CargarCategoriasAsync(_httpClientFactory.CreateClient("API"), model);
        return View("~/Views/Inventario/ProductoFormulario.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ProductosGestionar)]
    public async Task<IActionResult> Crear(ProductoViewModel model)
    {
        var client = _httpClientFactory.CreateClient("API");
        if (ModelState.IsValid)
        {
            try
            {
                using var response = await client.PostAsJsonAsync("api/Productos", Payload(model));
                if (response.IsSuccessStatusCode)
                {
                    var created = await response.Content.ReadFromJsonAsync<ProductoViewModel>();
                    TempData["InventarioExito"] = "El producto se registró correctamente.";
                    return created is null ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Detalle), new { id = created.IdProducto });
                }

                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar el producto."));
                _logger.LogWarning("La API rechazó el registro de producto. HTTP {StatusCode}.", (int)response.StatusCode);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogError(ex, "No se pudo registrar el producto {Codigo}.", model.Codigo);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }

        await CargarCategoriasAsync(client, model);
        return View("~/Views/Inventario/ProductoFormulario.cshtml", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ProductosGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Productos/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["InventarioError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el producto para editar.");
                return RedirectToAction(nameof(Index));
            }

            var model = await response.Content.ReadFromJsonAsync<ProductoViewModel>();
            if (model is null) return NotFound();
            model.IdColores = model.IdColors.Select(c => c.IdColor).ToList();
            await CargarCategoriasAsync(client, model);
            return View("~/Views/Inventario/ProductoFormulario.cshtml", model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo cargar el producto {IdProducto} para editar.", id);
            TempData["InventarioError"] = "No se pudo conectar con el servicio de inventario.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ProductosGestionar)]
    public async Task<IActionResult> Editar(int id, ProductoViewModel model)
    {
        model.IdProducto = id;
        var client = _httpClientFactory.CreateClient("API");
        if (ModelState.IsValid)
        {
            try
            {
                using var response = await client.PutAsJsonAsync($"api/Productos/{id}", Payload(model));
                if (response.IsSuccessStatusCode)
                {
                    TempData["InventarioExito"] = "El producto se actualizó correctamente.";
                    return RedirectToAction(nameof(Detalle), new { id });
                }
                if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar el producto."));
                _logger.LogWarning("La API rechazó la actualización del producto {IdProducto}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(ex, "No se pudo actualizar el producto {IdProducto}.", id);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }

        await CargarCategoriasAsync(client, model);
        return View("~/Views/Inventario/ProductoFormulario.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ProductosGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.DeleteAsync($"api/Productos/{id}");
            if (response.IsSuccessStatusCode) TempData["InventarioExito"] = "El producto se eliminó correctamente.";
            else if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            else
            {
                TempData["InventarioError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar el producto. Puede tener movimientos asociados.");
                _logger.LogWarning("La API rechazó la eliminación del producto {IdProducto}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(ex, "No se pudo eliminar el producto {IdProducto}.", id);
            TempData["InventarioError"] = "No se pudo conectar con el servicio. El producto no se eliminó desde la WEB.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCategoriasAsync(HttpClient client, ProductoViewModel model)
    {
        model.Categorias = [];
        model.Colores = [];
        if (!User.HasPermission(WebPermissions.CategoriasVer))
        {
            ModelState.AddModelError(string.Empty, "Tu perfil no puede consultar categorías, necesarias para seleccionar una categoría de producto.");
            return;
        }
        try
        {
            using var response = await client.GetAsync("api/CategoriaProductos");
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar las categorías."));
                return;
            }
            model.Categorias = (await response.Content.ReadFromJsonAsync<List<CategoriaProductoViewModel>>() ?? [])
                .Where(c => c.Activo || c.IdCategoria == model.IdCategoria)
                .OrderBy(c => c.NombreCategoria).ToList();
            using var colorResponse = await client.GetAsync("api/Colores");
            if (colorResponse.IsSuccessStatusCode)
            {
                var colors = await colorResponse.Content.ReadFromJsonAsync<List<ColorInventarioViewModel>>() ?? [];
                model.Colores = colors.Where(c => c.Activo || (model.IdColores ?? []).Contains(c.IdColor))
                    .OrderBy(c => c.NombreColor).ToList();
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo cargar el catálogo de categorías de productos.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio de categorías.");
        }
    }

    private async Task CargarNombreCategoriaAsync(HttpClient client, ProductoViewModel model)
    {
        if (!User.HasPermission(WebPermissions.CategoriasVer)) return;
        try
        {
            using var response = await client.GetAsync("api/CategoriaProductos");
            if (response.IsSuccessStatusCode)
            {
                var categories = await response.Content.ReadFromJsonAsync<List<CategoriaProductoViewModel>>() ?? [];
                model.NombreCategoria = categories.FirstOrDefault(c => c.IdCategoria == model.IdCategoria)?.NombreCategoria;
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(ex, "No se pudo resolver el nombre de la categoría {IdCategoria}.", model.IdCategoria);
        }
    }

    private static object Payload(ProductoViewModel model) => new
    {
        model.Codigo, model.NombreProducto, model.Descripcion, model.UnidadMedida,
        model.Presentacion, model.CantidadPresentacion, model.StockMinimo,
        model.IdCategoria, model.Activo, IdColores = model.IdColores ?? []
    };
}
