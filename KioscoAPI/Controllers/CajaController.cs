using KioscoAPI.Data;
using KioscoAPI.Models;
using KioscoAPI.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KioscoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CajaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CajaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("actual")]
        public async Task<ActionResult<CajaDto>> GetCajaActual()
        {
            // 1️⃣ Caja abierta con todo lo necesario
            var caja = await _context.Cajas
                .Include(c => c.Movimientos)
                .Include(c => c.Saldos)
                .FirstOrDefaultAsync(c => !c.Cerrada);

            if (caja == null)
                return NotFound("No hay una caja abierta");

            // 2️⃣ Ventas asociadas a esta caja (fuente consistente)
            var ventas = await _context.Ventas
                .Where(v => v.CajaId == caja.Id)
                .ToListAsync();

            // 3️⃣ Ventas por forma de pago (solo ventas)
            var ventasPorFormaPago = ventas
                .GroupBy(v => v.FormaPago)
                .Select(g => new CajaFormaPagoDto
                {
                    FormaPago = g.Key.ToString(),
                    Total = g.Sum(v => v.Total)
                })
                .ToList();

            var totalVentas = ventas.Sum(v => v.Total);

            // 4️⃣ Resumen por forma de pago
            //    Mantiene separación: ventas / ingresos / egresos / saldo real
            var resumenPorFormaPago = caja.Saldos
                .Select(s =>
                {
                    var ventasFp = ventas
                        .Where(v => v.FormaPago == s.FormaPago)
                        .Sum(v => v.Total);

                    var ingresosFp = caja.Movimientos
                        .Where(m => m.FormaPago == s.FormaPago &&
                                    m.Tipo == MovimientoCajaTipo.INGRESO)
                        .Sum(m => m.Monto);

                    var egresosFp = caja.Movimientos
                        .Where(m => m.FormaPago == s.FormaPago &&
                                    m.Tipo == MovimientoCajaTipo.EGRESO)
                        .Sum(m => m.Monto);

                    return new CajaResumenFormaPagoDto
                    {
                        FormaPago = s.FormaPago,
                        Ventas = ventasFp,
                        Ingresos = ingresosFp,
                        Egresos = egresosFp,
                        Saldo = s.SaldoFinal   // 🔥 fuente de verdad
                    };
                })
                .ToList();

            // 5️⃣ Totales manuales (informativos, no afectan el saldo)
            var ingresosManuales = caja.Movimientos
                .Where(m => m.Tipo == MovimientoCajaTipo.INGRESO)
                .Sum(m => m.Monto);

            var egresosManuales = caja.Movimientos
                .Where(m => m.Tipo == MovimientoCajaTipo.EGRESO)
                .Sum(m => m.Monto);

            // 6️⃣ Saldo total real (persistido)
            var saldoCaja = caja.Saldos.Sum(s => s.SaldoFinal);

            // 7️⃣ DTO final
            return new CajaDto
            {
                CajaId = caja.Id,
                Fecha = caja.FechaApertura,

                VentasPorFormaPago = ventasPorFormaPago,
                TotalVentas = totalVentas,

                TotalIngresosManuales = ingresosManuales,
                TotalEgresosManuales = egresosManuales,

                SaldoCaja = saldoCaja,

                ResumenPorFormaPago = resumenPorFormaPago,

                Movimientos = caja.Movimientos
                    .OrderByDescending(m => m.Fecha)
                    .Select(m => new CajaMovimientoDto
                    {
                        Id = m.Id,
                        Tipo = m.Tipo,
                        FormaPago = m.FormaPago,
                        Monto = m.Monto,
                        Concepto = m.Concepto,
                        Fecha = m.Fecha,
                        UsuarioId = m.UsuarioId
                    })
                    .ToList()
            };
        }


        [HttpGet]
        public async Task<IActionResult> GetCajas()
        {
            var cajas = await _context.Cajas
                .OrderByDescending(c => c.FechaApertura)
                .Select(c => new
                {
                    c.Id,
                    c.FechaApertura,
                    c.FechaCierre,

                    SaldoApertura = _context.CajaSaldos
                        .Where(s => s.CajaId == c.Id)
                        .Sum(s => (decimal?)s.SaldoInicial) ?? 0,

                    SaldoCierre = _context.CajaSaldos
                        .Where(s => s.CajaId == c.Id)
                        .Sum(s => (decimal?)s.SaldoFinal) ?? 0
                })
                .ToListAsync();

            var resultado = cajas.Select(c => new
            {
                c.Id,
                c.FechaApertura,
                c.FechaCierre,
                Abierta = c.FechaCierre == null,

                c.SaldoApertura,
                c.SaldoCierre
            });

            return Ok(resultado);
        }


        [HttpGet("{id}/resumen")]
        public async Task<IActionResult> GetCajaResumen(int id)
        {
            var caja = await _context.Cajas
                .FirstOrDefaultAsync(c => c.Id == id);

            if (caja == null)
                return NotFound();

            var movimientos = await _context.CajaMovimientos
                .Where(m => m.CajaId == id)
                .Select(m => new
                {
                    m.Id,
                    m.Tipo,
                    m.FormaPago,
                    m.Monto,
                    m.Concepto,
                    m.Fecha
                })
                .ToListAsync();

            var ventas = await _context.Ventas
                .Where(v => v.CajaId == id)
                .Select(v => new
                {
                    v.Id,
                    v.Fecha,
                    v.FormaPago,
                    v.Total,
                    v.Comentario
                })
                .ToListAsync();

            /* ==========================
               TOTALES SIMPLES
            ========================== */

            var totalVentas = ventas.Sum(v => v.Total);

            var totalIngresosManuales = movimientos
                .Where(m => m.Tipo == MovimientoCajaTipo.INGRESO)
                .Sum(m => m.Monto);

            var totalEgresosManuales = movimientos
                .Where(m => m.Tipo == MovimientoCajaTipo.EGRESO)
                .Sum(m => m.Monto);

            /* ==========================
               VENTAS POR FORMA DE PAGO
            ========================== */

            var ventasPorFormaPago = ventas
                .GroupBy(v => v.FormaPago)
                .Select(g => new
                {
                    FormaPago = g.Key,
                    Total = g.Sum(x => x.Total)
                })
                .ToList();

            /* ==========================
               RESUMEN POR FORMA DE PAGO
            ========================== */
            var formasDePago = Enum.GetValues(typeof(FormaPago))
                       .Cast<FormaPago>();

            var resumenPorFormaPago = formasDePago
    .Select(fp =>
    {
        var ventasFp = ventas
            .Where(v => v.FormaPago == fp)
            .Sum(v => v.Total);

        var ingresosFp = movimientos
            .Where(m => m.FormaPago == fp && m.Tipo == MovimientoCajaTipo.INGRESO)
            .Sum(m => m.Monto);

        var egresosFp = movimientos
            .Where(m => m.FormaPago == fp && m.Tipo == MovimientoCajaTipo.EGRESO)
            .Sum(m => m.Monto);

        return new
        {
            FormaPago = fp,
            Ventas = ventasFp,
            Ingresos = ingresosFp,
            Egresos = egresosFp,
            Saldo = ventasFp + ingresosFp - egresosFp
        };
    })
    .ToList();

            /* ==========================
               RESPUESTA FINAL
            ========================== */

            var resumen = new
            {
                caja.Id,
                caja.FechaApertura,
                caja.FechaCierre,
                caja.Cerrada,

                TotalVentas = totalVentas,
                TotalIngresosManuales = totalIngresosManuales,
                TotalEgresosManuales = totalEgresosManuales,
                SaldoCaja = totalVentas + totalIngresosManuales - totalEgresosManuales,

                VentasPorFormaPago = ventasPorFormaPago,
                ResumenPorFormaPago = resumenPorFormaPago,

                Movimientos = movimientos,
                Ventas = ventas
            };

            return Ok(resumen);
        }




        [HttpPost("abrir")]
        public async Task<IActionResult> AbrirCaja([FromBody] AbrirCajaDto dto)
        {
            // 1️⃣ Verificar si ya hay una caja abierta
            var cajaAbierta = await _context.Cajas
                .AnyAsync(c => !c.Cerrada);

            if (cajaAbierta)
                return BadRequest("Ya existe una caja abierta");

            // 2️⃣ Buscar última caja cerrada (si existe)
            var ultimaCajaCerrada = await _context.Cajas
                .Include(c => c.Saldos)
                .Where(c => c.Cerrada)
                .OrderByDescending(c => c.FechaCierre)
                .FirstOrDefaultAsync();

            // 3️⃣ Crear nueva caja
            var nuevaCaja = new Caja
            {
                FechaApertura = DateTime.Now,
                Cerrada = false,
                UsuarioAperturaId = dto.UsuarioId,
                UsuarioCierreId ="",
                Movimientos = new List<CajaMovimiento>(),
                Saldos = new List<CajaSaldo>()
            };

            // 4️⃣ Inicializar saldos por forma de pago
            foreach (FormaPago formaPago in Enum.GetValues(typeof(FormaPago)))
            {
                decimal saldoInicial = 0;

                // Si hay caja anterior, copiar saldo final
                if (ultimaCajaCerrada != null)
                {
                    var saldoAnterior = ultimaCajaCerrada.Saldos
                        .FirstOrDefault(s => s.FormaPago == formaPago) ;

                    if (saldoAnterior != null)
                        saldoInicial = saldoAnterior.SaldoFinal;
                }

                nuevaCaja.Saldos.Add(new CajaSaldo
                {
                    FormaPago = formaPago,
                    SaldoInicial = saldoInicial,
                    SaldoFinal = saldoInicial
                });
            }

            // 5️⃣ Guardar
            _context.Cajas.Add(nuevaCaja);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }

            return Ok(new
            {
                mensaje = "Caja abierta correctamente",
                cajaId = nuevaCaja.Id,
                fechaApertura = nuevaCaja.FechaApertura
            });
        }


        [HttpPost("movimiento")]
        public async Task<IActionResult> RegistrarMovimiento([FromBody] CajaMovimientoCreateDto dto)
        {
            var caja = await _context.Cajas
                .Include(c => c.Movimientos)
                .Include(c => c.Saldos)
                .FirstOrDefaultAsync(c => !c.Cerrada);

            if (caja == null)
                return BadRequest("No hay una caja abierta");

            var saldo = caja.Saldos
                .First(s => s.FormaPago == dto.FormaPago); // 🔥 debe existir

            // ❌ Regla de negocio
            if (dto.Tipo == MovimientoCajaTipo.EGRESO && saldo.SaldoFinal < dto.Monto)
                return BadRequest("Saldo insuficiente para realizar el egreso");

            var movimiento = new CajaMovimiento
            {
                Tipo = dto.Tipo,
                FormaPago = dto.FormaPago,
                Monto = dto.Monto,
                Concepto = dto.Concepto,
                Fecha = DateTime.Now,
                CajaId = caja.Id,
                UsuarioId= dto.UsuarioId
            };

            caja.Movimientos.Add(movimiento);

            // ➕➖ Impacto inmediato
            saldo.SaldoFinal += dto.Tipo == MovimientoCajaTipo.INGRESO
                ? dto.Monto
                : -dto.Monto;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Movimiento registrado correctamente" });
        }



        [HttpPost("cerrar")]
        public async Task<IActionResult> CerrarCaja([FromBody] CerrarCajaDto dto)
        {
            // 1️⃣ Buscar caja abierta
            var caja = await _context.Cajas
                .FirstOrDefaultAsync(c => !c.Cerrada);

            if (caja == null)
                return BadRequest("No hay una caja abierta para cerrar");

            // 2️⃣ Evitar doble cierre
            if (caja.Cerrada)
                return BadRequest("La caja ya está cerrada");

            // 3️⃣ Cerrar caja
            caja.Cerrada = true;
            caja.FechaCierre = DateTime.Now;
            caja.UsuarioCierreId = dto.UsuarioId;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Caja cerrada correctamente",
                cajaId = caja.Id,
                fechaCierre = caja.FechaCierre
            });
        }

        [HttpGet("estado")]
        public async Task<ActionResult<CajaEstadoDto>> GetEstadoCaja()
        {
            var cajaAbierta = await _context.Cajas
                .Where(c => c.FechaCierre == null)
                .Select(c => new CajaEstadoDto
                {
                    Abierta = true,
                    CajaId = c.Id,
                    FechaApertura = c.FechaApertura
                })
                .FirstOrDefaultAsync();

            if (cajaAbierta == null)
            {
                return Ok(new CajaEstadoDto
                {
                    Abierta = false
                });
            }

            return Ok(cajaAbierta);
        }

    }
}
