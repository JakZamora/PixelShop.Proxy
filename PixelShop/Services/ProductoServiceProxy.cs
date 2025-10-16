using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using PixelShop.Domain;
using System.Diagnostics;

namespace PixelShop.Services;

public sealed class ProductoServiceProxy : IProductoService
{
    private readonly IProductoService _real;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ProductoServiceProxy> _log;
    private readonly IHttpContextAccessor _ctx;

    public ProductoServiceProxy(
        IProductoService real, IMemoryCache cache, ILogger<ProductoServiceProxy> log, IHttpContextAccessor ctx)
    { _real = real; _cache = cache; _log = log; _ctx = ctx; }

    public async Task<ProductoDto?> GetByIdAsync(int id, CancellationToken ct = default)
        => await Cachear($"prod:{id}", () => _real.GetByIdAsync(id, ct));

    public async Task<int> GetPrecioConImpuestoAsync(int id, CancellationToken ct = default)
        => await Cachear($"precioiva:{id}", () => _real.GetPrecioConImpuestoAsync(id, ct));

    private async Task<T> Cachear<T>(string key, Func<Task<T>> factory)
    {
        var sw = Stopwatch.StartNew();
        if (_cache.TryGetValue(key, out T val))
        {
            SetHeaders(hit: true, key, sw.ElapsedMilliseconds);
            _log.LogInformation("HIT {Key}", key);
            return val!;
        }

        _log.LogInformation("MISS {Key}", key);
        val = await factory();
        if (val is not null) _cache.Set(key, val, TimeSpan.FromMinutes(2));
        SetHeaders(hit: false, key, sw.ElapsedMilliseconds);
        return val!;
    }

    private void SetHeaders(bool hit, string key, double ms)
    {
        var http = _ctx.HttpContext;
        if (http is null) return;
        http.Response.Headers["X-Proxy-Cache"] = hit ? "HIT" : "MISS";
        http.Response.Headers["X-Proxy-Key"] = key;
        http.Response.Headers["X-Proxy-Duration-ms"] = ((long)ms).ToString();
        http.Response.Headers["X-Proxy-Served-By"] = nameof(ProductoServiceProxy);
    }
    public void LimpiarCache()
    {
        _cache.Remove("producto_todos");
        
        _log.LogWarning("🧹 Caché de productos limpiada manualmente");
    }

}
