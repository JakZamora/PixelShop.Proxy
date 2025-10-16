using PixelShop.Domain;

namespace PixelShop.Services;

public sealed class ProductoService : IProductoService
{
    private static readonly List<ProductoDto> _data = new()
    {
        new(1, "Teclado Mecánico", 999m),
        new(2, "Mouse Inalámbrico", 599m),
        new(3, "Monitor 27\"", 4999m),
    };

    public async Task<ProductoDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await Task.Delay(600, ct); 
        return _data.FirstOrDefault(p => p.Id == id);
    }

    public async Task<int> GetPrecioConImpuestoAsync(int id, CancellationToken ct = default)
    {
        await Task.Delay(400, ct);
        var p = _data.FirstOrDefault(p => p.Id == id);
        if (p is null) return -1;
        return (int)Math.Round(p.Precio * 1.16m, 0); // IVA 16%
    }
}
