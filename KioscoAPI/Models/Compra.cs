namespace KioscoAPI.Models
{
    public class Compra
    {
        public int Id { get; set; }
        public int ProveedorId { get; set; }
        public Proveedor Proveedor { get; set; } = null!;
        public string UsuarioId { get; set; }
        public ApplicationUser Usuario { get; set; } = null!;
        public decimal Total { get; set; }
        public string? Comentario { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public List<CompraItem> Items { get; set; } = new();
    }

    public class CompraItem
    {
        public int Id { get; set; }
        public int CompraId { get; set; }
        public Compra Compra { get; set; } = null!;
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;
        public decimal Cantidad { get; set; }
        public decimal PrecioCompra { get; set; }
    }
}
