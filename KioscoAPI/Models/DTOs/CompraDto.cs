namespace KioscoAPI.Models.DTOs
{
    public class CompraDto
    {
        public int ProveedorId { get; set; }
        public string UsuarioId { get; set; }
        public decimal Total { get; set; }
        public string? Comentario { get; set; }
        public List<CompraItemDto> Items { get; set; } = new();
    }

    public class CompraItemDto
    {
        public int ProductoId { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioCompra { get; set; }
    }
}
