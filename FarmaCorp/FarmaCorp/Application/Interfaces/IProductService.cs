public interface IProductService
{
    Task<(int idProducto, string uniqueCodigo, decimal precio)> CreateProductAsync(CreateProductDto dto);
    Task<(int idCodigoBarra, string uniqueCodigo)> AssignBarcodeAsync(int idProducto);
    Task AssignCategoryAsync(int idProducto, int idCategoria);
}
