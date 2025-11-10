public interface ISaleService
{
    Task<(int idVenta, decimal precioUnitario, decimal descuento, decimal total)> RegisterSaleAsync(int idProducto, string? cliente, int cantidad);
}
