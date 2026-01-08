namespace KioscoAPI.Models
{
    public class CajaSaldo
    {
        public int Id { get; set; }

        public int CajaId { get; set; }
        public Caja Caja { get; set; }

        public FormaPago FormaPago { get; set; }

        public decimal SaldoInicial { get; set; }
        public decimal SaldoFinal { get; set; }
    }
}
