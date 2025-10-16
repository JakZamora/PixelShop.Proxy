namespace PixelShop.Domain
{
    public interface IProductoService
    {
        Task<ProductoDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> GetPrecioConImpuestoAsync(int id, CancellationToken ct = default);
    }

    public record ProductoDto(int Id, string Nombre, decimal Precio);
}
