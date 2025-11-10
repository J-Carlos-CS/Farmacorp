public record CreateProductDto(string Nombre, decimal Costo, int InitialStock, int? IdTipoProducto, DateTime? FechaVencimiento, string? Observaciones);
