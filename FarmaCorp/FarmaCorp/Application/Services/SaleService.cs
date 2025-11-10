using FarmaCorp.Infrastructure.UnitOfWork;
using Microsoft.Data.SqlClient;

public class SaleService : ISaleService
{
    private readonly IUnitOfWork _uow;
    public SaleService(IUnitOfWork uow) { _uow = uow; }

    public async Task<(int idVenta, decimal precioUnitario, decimal descuento, decimal total)> RegisterSaleAsync(int idProducto, string? cliente, int cantidad)
    {
        var parameters = new Dictionary<string, object?>()
        {
            {"@IdProducto", idProducto},
            {"@Cliente", cliente ?? (object)DBNull.Value},
            {"@Cantidad", cantidad},
            {"@OutIdVenta", new SqlParameter("@OutIdVenta", System.Data.SqlDbType.Int) {Direction = System.Data.ParameterDirection.Output}},
            {"@OutPrecioUnit", new SqlParameter("@OutPrecioUnit", System.Data.SqlDbType.Decimal) {Direction = System.Data.ParameterDirection.Output, Precision=18, Scale=4}},
            {"@OutDescuento", new SqlParameter("@OutDescuento", System.Data.SqlDbType.Decimal) {Direction = System.Data.ParameterDirection.Output, Precision=18, Scale=4}},
            {"@OutTotal", new SqlParameter("@OutTotal", System.Data.SqlDbType.Decimal) {Direction = System.Data.ParameterDirection.Output, Precision=18, Scale=4}}
        };

        var res = await _uow.ExecuteStoredProcedureAsync("Farmacorp.usp_RegisterSale", parameters);
        int idVenta = Convert.ToInt32(res["@OutIdVenta"]);
        decimal precio = Convert.ToDecimal(res["@OutPrecioUnit"]);
        decimal desc = Convert.ToDecimal(res["@OutDescuento"]);
        decimal total = Convert.ToDecimal(res["@OutTotal"]);
        return (idVenta, precio, desc, total);
    }
}
