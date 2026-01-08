namespace KioscoAPI.Models.DTOs
{
    public class StockDto
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Stock { get; set; }
    }
}
