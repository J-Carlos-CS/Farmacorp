using FarmaCorp.Infrastructure.UnitOfWork;
using Microsoft.Data.SqlClient;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _uow;
    public ProductService(IUnitOfWork uow) { _uow = uow; }

    public async Task<(int idProducto, string uniqueCodigo, decimal precio)> CreateProductAsync(CreateProductDto dto)
    {
        var parameters = new Dictionary<string, object?>()
        {
            {"@Nombre", dto.Nombre},
            {"@Costo", dto.Costo},
            {"@IdTipoProducto", dto.IdTipoProducto},
            {"@FechaVencimiento", dto.FechaVencimiento},
            {"@Observaciones", dto.Observaciones ?? (object)DBNull.Value},
            {"@InitialStock", dto.InitialStock},
            {"@OutIdProducto", new SqlParameter("@OutIdProducto", System.Data.SqlDbType.Int) {Direction = System.Data.ParameterDirection.Output}},
            {"@UniqueCodigoOut", new SqlParameter("@UniqueCodigoOut", System.Data.SqlDbType.NVarChar, 100) {Direction = System.Data.ParameterDirection.Output}},
            {"@PrecioOut", new SqlParameter("@PrecioOut", System.Data.SqlDbType.Decimal) {Direction = System.Data.ParameterDirection.Output, Precision = 18, Scale = 4}}
        };

        var res = await _uow.ExecuteStoredProcedureAsync("Farmacorp.usp_CreateProductERP", parameters);

        int idProducto = Convert.ToInt32(res["@OutIdProducto"]);
        string uniqueCodigo = res["@UniqueCodigoOut"]?.ToString() ?? string.Empty;
        decimal precio = res["@PrecioOut"] is null ? 0 : Convert.ToDecimal(res["@PrecioOut"]);
        return (idProducto, uniqueCodigo, precio);
    }

    public async Task<(int idCodigoBarra, string uniqueCodigo)> AssignBarcodeAsync(int idProducto)
    {
        var parameters = new Dictionary<string, object?>()
        {
            {"@IdProducto", idProducto},
            {"@OutIdCodigoBarra", new SqlParameter("@OutIdCodigoBarra", System.Data.SqlDbType.Int) {Direction = System.Data.ParameterDirection.Output}},
            {"@OutUniqueCodigo", new SqlParameter("@OutUniqueCodigo", System.Data.SqlDbType.NVarChar, 100) {Direction = System.Data.ParameterDirection.Output}}
        };
        var res = await _uow.ExecuteStoredProcedureAsync("Farmacorp.usp_AssignBarcode", parameters);
        int idCodigo = Convert.ToInt32(res["@OutIdCodigoBarra"]);
        string unique = res["@OutUniqueCodigo"]?.ToString() ?? string.Empty;
        return (idCodigo, unique);
    }

    public async Task AssignCategoryAsync(int idProducto, int idCategoria)
    {
        var parameters = new Dictionary<string, object?>()
        {
            {"@IdProducto", idProducto},
            {"@IdCategoria", idCategoria}
        };
        await _uow.ExecuteStoredProcedureAsync("Farmacorp.usp_AssignProductCategory", parameters);



    }
}