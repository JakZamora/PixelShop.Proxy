using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;   
using PixelShop.Domain;
using PixelShop.Services;

namespace PixelShop.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _svc;
    public ProductosController(IProductoService svc) => _svc = svc;

    // GET /api/productos/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> Get(int id, CancellationToken ct)
        => (await _svc.GetByIdAsync(id, ct)) is { } dto ? Ok(dto) : NotFound();

    // GET /api/productos/{id}/precio-iva
    [HttpGet("{id:int}/precio-iva")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<int>> PrecioIva(int id, CancellationToken ct)
    {
        var p = await _svc.GetPrecioConImpuestoAsync(id, ct);
        return p < 0 ? NotFound() : Ok(p);
    }

    // POST /api/productos/clear-cache?key=prod:1   (o precioiva:1)
    [HttpPost("clear-cache")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult ClearCache([FromServices] IMemoryCache cache, [FromQuery] string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return BadRequest(new { error = "Falta 'key'." });
        cache.Remove(key);
        return Ok(new { cleared = key });
    }
    [HttpPost("clearcacheproxy")]
    public IActionResult ClearCache()
    {
        if (_svc is ProductoServiceProxy proxy)
        {
            proxy.LimpiarCache();
            return Ok("🧹 Caché limpiada desde el controller");
        }

        return BadRequest("❌ No se puede limpiar caché si no es un proxy");
    }

}
