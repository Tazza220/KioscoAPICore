namespace KioscoAPI.Models.DTOs
{
    public class VentaRequest
    {
        public string VendedorId { get; set; }
        public decimal Total { get; set; }
        public FormaPago FormaPago { get; set; }   // ej: "EFECTIVO", "DEBITO", "CREDITO"
        public string? Comentario { get; set; }

        public List<VentaItemRequest> Items { get; set; }
    }

    public class VentaItemRequest
    {
        public int ProductoId { get; set; }
        public decimal Cantidad { get; set; }
        public decimal? PrecioUnitario { get; set; } // 👈 opcional
    }
    public class ComentarioRequest
    {
        public string Comentario { get; set; } = "";
    }
}
