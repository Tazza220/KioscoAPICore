namespace KioscoAPI.Models
{
    public class Producto
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string CodigoBarra { get; set; }

        public bool PrecioVariable { get; set; } = false;  // NUEVO
    }
}
