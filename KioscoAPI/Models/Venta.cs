namespace KioscoAPI.Models
{
    public class Venta
    {
        public int Id { get; set; }
        public int CajaId { get; set; }
        public Caja Caja { get; set; }
        public string VendedorId {  get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public decimal Total { get; set; }
        public FormaPago FormaPago { get; set; } = FormaPago.Efectivo;
        public string? Comentario { get; set; }

        public List<VentaItem> Items { get; set; } = new();
    }

    public enum FormaPago
    {
        Efectivo = 1,
        Debito = 2,
        Credito = 3,
        Transferencia = 4,
        Otro = 5
    }

    public class VentaItem
    {
        public int Id { get; set; }

        public int ProductoId { get; set; }
        public Producto Producto { get; set; }

        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }

        public int VentaId { get; set; }
        public Venta Venta { get; set; }
    }
}
