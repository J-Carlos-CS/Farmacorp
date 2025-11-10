public class App
{
    private readonly IProductService _productService;
    private readonly ISaleService _saleService;

    public App(IProductService productService, ISaleService saleService)
    {
        _productService = productService;
        _saleService = saleService;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Farmacorp POS Express - Menu");
            Console.WriteLine("1. Crear Producto ERP");
            Console.WriteLine("2. Asignar Código de Barra");
            Console.WriteLine("3. Asignar Categoría");
            Console.WriteLine("4. Registrar Venta");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");
            var opt = Console.ReadLine();
            try
            {
                if (opt == "1")
                {
                    Console.Write("Nombre: ");
                    var nombre = Console.ReadLine() ?? "";
                    Console.Write("Costo: ");
                    var costo = decimal.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Stock Inicial: ");
                    var stock = int.Parse(Console.ReadLine() ?? "0");
                    var dto = new CreateProductDto(nombre, costo, stock, null, null, null);
                    var res = await _productService.CreateProductAsync(dto);
                    Console.WriteLine($"Producto creado Id={res.idProducto} UniqueCodigo={res.uniqueCodigo} Precio={res.precio}");
                }
                else if (opt == "2")
                {
                    Console.Write("IdProducto: ");
                    var id = int.Parse(Console.ReadLine() ?? "0");
                    var res = await _productService.AssignBarcodeAsync(id);
                    Console.WriteLine($"Codigo asignado Id={res.idCodigoBarra} Unique={res.uniqueCodigo}");
                }
                else if (opt == "3")
                {
                    Console.Write("IdProducto: ");
                    var idp = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("IdCategoria: ");
                    var idc = int.Parse(Console.ReadLine() ?? "0");
                    await _productService.AssignCategoryAsync(idp, idc);
                    Console.WriteLine("Categoría asignada.");
                }
                else if (opt == "4")
                {
                    Console.Write("IdProducto: ");
                    var idp = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Cliente: ");
                    var cliente = Console.ReadLine();
                    Console.Write("Cantidad: ");
                    var qty = int.Parse(Console.ReadLine() ?? "0");
                    var sale = await _saleService.RegisterSaleAsync(idp, cliente, qty);
                    Console.WriteLine($"Venta Id={sale.idVenta} PrecioUnit={sale.precioUnitario} Descuento={sale.descuento} Total={sale.total}");
                }
                else if (opt == "0") break;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            Console.WriteLine("Presiona Enter para continuar...");
            Console.ReadLine();
        }
    }
}
