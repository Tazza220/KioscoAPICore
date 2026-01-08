namespace KioscoAPI.Models
{
    public class Caja
    {
        public int Id { get; set; }
        public DateTime FechaApertura { get; set; } = DateTime.Now;

        public DateTime? FechaCierre { get; set; }

        public bool Cerrada { get; set; } = false;

        public string UsuarioAperturaId { get; set; }

        public string UsuarioCierreId { get; set; }

        public ICollection<CajaMovimiento> Movimientos { get; set; } = new List<CajaMovimiento>();
        public ICollection<CajaSaldo> Saldos { get; set; } = new List<CajaSaldo>();
    }
}
