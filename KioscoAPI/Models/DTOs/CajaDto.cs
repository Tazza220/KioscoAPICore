namespace KioscoAPI.Models.DTOs
{
    public class CajaDto
    {
        public int CajaId { get; set; }
        public DateTime Fecha { get; set; }

        public List<CajaFormaPagoDto> VentasPorFormaPago { get; set; }
        public decimal TotalVentas { get; set; }

        public decimal TotalIngresosManuales { get; set; }
        public decimal TotalEgresosManuales { get; set; }

        public decimal SaldoCaja { get; set; }

        public List<CajaMovimientoDto> Movimientos { get; set; }
        public List<CajaResumenFormaPagoDto> ResumenPorFormaPago { get; internal set; }
    }

    public class CajaFormaPagoDto
    {
        public string FormaPago { get; set; }
        public decimal Total { get; set; }
    }

    public class CajaResumenFormaPagoDto
    {
        public FormaPago FormaPago { get; set; }
        public decimal Ventas { get; set; }
        public decimal Ingresos { get; set; }
        public decimal Egresos { get; set; }
        public decimal Saldo { get; set; }
    }

    public class CajaMovimientoDto
    {
        public int Id { get; set; }
        public FormaPago FormaPago { get; set; }
        public MovimientoCajaTipo Tipo { get; set; }
        public decimal Monto { get; set; }
        public string Concepto { get; set; }
        public DateTime Fecha { get; set; }
        public string UsuarioId { get; set; }
    }

    public class CajaMovimientoCreateDto
    {
        public FormaPago FormaPago { get; set; }
        public MovimientoCajaTipo Tipo { get; set; }
        public decimal Monto { get; set; }
        public string Concepto { get; set; }
        public string UsuarioId { get; set; }
    }

    public enum MovimientoCajaTipo
    {
        INGRESO = 1,
        EGRESO = 2
    }

    public class AbrirCajaDto
    {
        public string UsuarioId { get; set; }
    }

    public class CerrarCajaDto
    {
        public string UsuarioId { get; set; }
    }

    public class CajaEstadoDto
    {
        public bool Abierta { get; set; }
        public int? CajaId { get; set; }
        public DateTime? FechaApertura { get; set; }
    }

}
