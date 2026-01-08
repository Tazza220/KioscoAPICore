using KioscoAPI.Models.DTOs;

namespace KioscoAPI.Models
{
    public class CajaMovimiento
    {
        public int Id { get; set; }

        public FormaPago FormaPago { get; set; }   // ⭐ NUEVO

        public int CajaId { get; set; }
        public Caja Caja { get; set; }

        public MovimientoCajaTipo Tipo { get; set; }

        public decimal Monto { get; set; }

        public string Concepto { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public string UsuarioId { get; set; }
    }
}
