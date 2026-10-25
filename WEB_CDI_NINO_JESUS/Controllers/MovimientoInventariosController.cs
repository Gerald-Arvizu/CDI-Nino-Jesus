using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class MovimientoInventariosController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<MovimientoInventariosController> _logger;

    public MovimientoInventariosController(IHttpClientFactory httpClientFactory, ILogger<MovimientoInventariosController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MovimientosInventarioVer)]
    public async Task<IActionResult> Index(string? buscar, string? tipo, DateTime? fechaDesde, DateTime? fechaHasta, int? idUsuario)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/MovimientoInventarios");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los movimientos.");
                return View("~/Views/Inventario/Movimientos.cshtml", new List<MovimientoInventarioViewModel>());
            }
            var movements = await response.Content.ReadFromJsonAsync<List<MovimientoInventarioViewModel>>() ?? [];
            if (User.HasPermission(WebPermissions.ProductosVer))
            {
                using var productResponse = await client.GetAsync("api/Productos");
                if (productResponse.IsSuccessStatusCode)
                {
                    var products = await productResponse.Content.ReadFromJsonAsync<List<ProductoViewModel>>() ?? [];
                    var byId = products.ToDictionary(p => p.IdProducto);
                    foreach (var movement in movements)
                    {
                        if (byId.TryGetValue(movement.IdProducto, out var product))
                        {
                            movement.NombreProducto = product.NombreProducto;
                            movement.CodigoProducto = product.Codigo;
                        }
                    }
                }
            }
            if (!string.IsNullOrWhiteSpace(buscar))
                movements = movements.Where(m => (m.NombreProducto?.Contains(buscar, StringComparison.OrdinalIgnoreCase) ?? false)
                    || (m.CodigoProducto?.Contains(buscar, StringComparison.OrdinalIgnoreCase) ?? false)
                    || m.IdProducto.ToString(CultureInfo.InvariantCulture).Contains(buscar, StringComparison.OrdinalIgnoreCase)).ToList();
            if (tipo is "ENTRADA" or "SALIDA") movements = movements.Where(m => m.TipoMovimiento == tipo).ToList();
            if (fechaDesde.HasValue) movements = movements.Where(m => m.FechaMovimiento.Date >= fechaDesde.Value.Date).ToList();
            if (fechaHasta.HasValue) movements = movements.Where(m => m.FechaMovimiento.Date <= fechaHasta.Value.Date).ToList();
            if (idUsuario is > 0) movements = movements.Where(m => m.IdUsuario == idUsuario.Value).ToList();
            ViewBag.Buscar = buscar;
            ViewBag.Tipo = tipo;
            ViewBag.FechaDesde = fechaDesde?.ToString("yyyy-MM-dd");
            ViewBag.FechaHasta = fechaHasta?.ToString("yyyy-MM-dd");
            ViewBag.IdUsuario = idUsuario;
            return View("~/Views/Inventario/Movimientos.cshtml", movements.OrderByDescending(m => m.FechaMovimiento).ThenByDescending(m => m.IdMovimiento).ToList());
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudieron consultar los movimientos de inventario.");
            ViewBag.Error = "No se pudo conectar con el servicio de movimientos.";
            return View("~/Views/Inventario/Movimientos.cshtml", new List<MovimientoInventarioViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MovimientosInventarioVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/MovimientoInventarios/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["InventarioError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar el movimiento.");
                return RedirectToAction(nameof(Index));
            }
            var model = await response.Content.ReadFromJsonAsync<MovimientoInventarioViewModel>();
            if (model is null) return NotFound();
            await CargarNombreProductoAsync(client, model);
            return View("~/Views/Inventario/MovimientoDetalle.cshtml", model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo consultar el movimiento {IdMovimiento}.", id);
            TempData["InventarioError"] = "No se pudo conectar con el servicio de movimientos.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MovimientosInventarioGestionar)]
    public async Task<IActionResult> Crear()
    {
        var model = new MovimientoInventarioViewModel { FechaMovimiento = DateTime.Now };
        if (!ObtenerIdUsuario(out var idUsuario))
            ModelState.AddModelError(string.Empty, "La sesión no contiene un identificador de usuario válido para registrar el movimiento.");
        else model.IdUsuario = idUsuario;
        await CargarProductosAsync(_httpClientFactory.CreateClient("API"), model);
        return View("~/Views/Inventario/MovimientoFormulario.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.MovimientosInventarioGestionar)]
    public async Task<IActionResult> Crear(MovimientoInventarioViewModel model)
    {
        if (model.CantidadPaquetes == 0 && model.CantidadUnidades == 0)
            ModelState.AddModelError(nameof(model.CantidadUnidades), "Indique una cantidad de paquetes o unidades mayor que cero.");
        if (!ObtenerIdUsuario(out var idUsuario))
            ModelState.AddModelError(string.Empty, "La sesión no contiene un identificador de usuario válido para registrar el movimiento.");
        else model.IdUsuario = idUsuario;

        var client = _httpClientFactory.CreateClient("API");
        if (ModelState.IsValid)
        {
            try
            {
                using var response = await client.PostAsJsonAsync("api/MovimientoInventarios", Payload(model));
                if (response.IsSuccessStatusCode)
                {
                    var created = await response.Content.ReadFromJsonAsync<MovimientoInventarioViewModel>();
                    TempData["InventarioExito"] = "El movimiento se registró correctamente.";
                    return created is null ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Detalle), new { id = created.IdMovimiento });
                }
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar el movimiento."));
                _logger.LogWarning("La API rechazó el registro de movimiento. HTTP {StatusCode}.", (int)response.StatusCode);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogError(ex, "No se pudo registrar movimiento para el producto {IdProducto}.", model.IdProducto);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }
        await CargarProductosAsync(client, model);
        return View("~/Views/Inventario/MovimientoFormulario.cshtml", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MovimientosInventarioGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/MovimientoInventarios/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["InventarioError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el movimiento para editar.");
                return RedirectToAction(nameof(Index));
            }
            var model = await response.Content.ReadFromJsonAsync<MovimientoInventarioViewModel>();
            if (model is null) return NotFound();
            await CargarProductosAsync(client, model);
            return View("~/Views/Inventario/MovimientoFormulario.cshtml", model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo cargar el movimiento {IdMovimiento} para editar.", id);
            TempData["InventarioError"] = "No se pudo conectar con el servicio de movimientos.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.MovimientosInventarioGestionar)]
    public async Task<IActionResult> Editar(int id, MovimientoInventarioViewModel model)
    {
        model.IdMovimiento = id;
        if (model.CantidadPaquetes == 0 && model.CantidadUnidades == 0)
            ModelState.AddModelError(nameof(model.CantidadUnidades), "Indique una cantidad de paquetes o unidades mayor que cero.");
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var currentResponse = await client.GetAsync($"api/MovimientoInventarios/{id}");
            if (currentResponse.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!currentResponse.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(currentResponse, "No se pudo verificar el movimiento actual."));
            }
            else
            {
                var current = await currentResponse.Content.ReadFromJsonAsync<MovimientoInventarioViewModel>();
                if (current is null) return NotFound();
                model.IdUsuario = current.IdUsuario;
            }

            if (ModelState.IsValid)
            {
                using var response = await client.PutAsJsonAsync($"api/MovimientoInventarios/{id}", Payload(model));
                if (response.IsSuccessStatusCode)
                {
                    TempData["InventarioExito"] = "El movimiento se actualizó correctamente.";
                    return RedirectToAction(nameof(Detalle), new { id });
                }
                if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar el movimiento."));
                _logger.LogWarning("La API rechazó la actualización del movimiento {IdMovimiento}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo actualizar el movimiento {IdMovimiento}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }
        await CargarProductosAsync(client, model);
        return View("~/Views/Inventario/MovimientoFormulario.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.MovimientosInventarioGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").DeleteAsync($"api/MovimientoInventarios/{id}");
            if (response.IsSuccessStatusCode) TempData["InventarioExito"] = "El movimiento se eliminó correctamente.";
            else if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            else
            {
                TempData["InventarioError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar el movimiento.");
                _logger.LogWarning("La API rechazó la eliminación del movimiento {IdMovimiento}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(ex, "No se pudo eliminar el movimiento {IdMovimiento}.", id);
            TempData["InventarioError"] = "No se pudo conectar con el servicio. El movimiento no se eliminó desde la WEB.";
        }
        return RedirectToAction(nameof(Index));
    }

    private bool ObtenerIdUsuario(out int idUsuario)
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), NumberStyles.None, CultureInfo.InvariantCulture, out idUsuario)
            && idUsuario > 0;
    }

    private async Task CargarProductosAsync(HttpClient client, MovimientoInventarioViewModel model)
    {
        model.Productos = [];
        if (!User.HasPermission(WebPermissions.ProductosVer))
        {
            ModelState.AddModelError(string.Empty, "Tu perfil no puede consultar productos, necesarios para seleccionar el artículo del movimiento.");
            return;
        }
        try
        {
            using var response = await client.GetAsync("api/Productos");
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los productos."));
                return;
            }
            model.Productos = (await response.Content.ReadFromJsonAsync<List<ProductoViewModel>>() ?? [])
                .Where(p => p.Activo || p.IdProducto == model.IdProducto)
                .OrderBy(p => p.NombreProducto).ToList();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo cargar la lista de productos para los movimientos.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio de productos.");
        }
    }

    private async Task CargarNombreProductoAsync(HttpClient client, MovimientoInventarioViewModel model)
    {
        if (!User.HasPermission(WebPermissions.ProductosVer)) return;
        try
        {
            using var response = await client.GetAsync($"api/Productos/{model.IdProducto}");
            if (response.IsSuccessStatusCode)
            {
                var product = await response.Content.ReadFromJsonAsync<ProductoViewModel>();
                model.NombreProducto = product?.NombreProducto;
                model.CodigoProducto = product?.Codigo;
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(ex, "No se pudo resolver el producto {IdProducto} del movimiento.", model.IdProducto);
        }
    }

    private static object Payload(MovimientoInventarioViewModel model) => new
    {
        model.IdProducto, model.IdUsuario, model.TipoMovimiento, model.CantidadPaquetes,
        model.CantidadUnidades, model.FechaMovimiento, model.Observacion
    };
}
