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
    public class VentasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VentasController(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------
        // GET: Todas las ventas
        // ------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Items)
                .ThenInclude(i => i.Producto)
                .OrderByDescending(v => v.Id)
                .ToListAsync();

            return Ok(ventas);
        }


        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> GetVentaDetalle(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Items)
                .ThenInclude(i => i.Producto)
                .Where(v => v.Id == id)
                .Select(v => new
                {
                    v.Id,
                    v.Fecha,
                    v.Total,
                    v.FormaPago,
                    v.Comentario,
                    Items = v.Items.Select(i => new
                    {
                        i.Producto.Nombre,
                        i.Cantidad,
                        i.PrecioUnitario,
                        Subtotal = i.Cantidad * i.PrecioUnitario
                    })
                })
                .FirstOrDefaultAsync();

            if (venta == null)
                return NotFound();

            return Ok(venta);
        }


        // ------------------------------------------------------
        // GET: Detalle de venta por ID
        // ------------------------------------------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Items)
                .ThenInclude(i => i.Producto)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
                return NotFound();

            return Ok(venta);
        }


        // GET api/ventas
        [HttpGet("Historial")]
        public async Task<ActionResult<IEnumerable<object>>> GetHistorial()
        {
            // 1️⃣ Buscar caja abierta
            var caja = await _context.Cajas
                .AsNoTracking()
                .FirstOrDefaultAsync(c => !c.Cerrada);

            if (caja == null)
                return Ok(new List<object>()); // historial vacío si no hay caja

            // 2️⃣ Ventas solo de esa caja
            var ventas = await _context.Ventas
                .Where(v => v.CajaId == caja.Id)
                .OrderByDescending(v => v.Fecha)
                .Select(v => new
                {
                    v.Id,
                    v.Fecha,
                    v.FormaPago,
                    v.Total,
                    v.Comentario
                })
                .ToListAsync();

            return Ok(ventas);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVenta(int id)
        {
            var venta = await _context.Ventas
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
                return NotFound("Venta inexistente");

            // 1️⃣ obtener caja abierta
            var caja = await _context.Cajas
                .Include(c => c.Saldos)
                .FirstOrDefaultAsync(c => !c.Cerrada);

            if (caja == null)
                return BadRequest("No hay una caja abierta");

            // 2️⃣ obtener saldo según forma de pago
            var saldo = caja.Saldos
                .FirstOrDefault(s => s.FormaPago == venta.FormaPago);

            if (saldo == null)
                return BadRequest("No existe saldo para esa forma de pago");

            // 3️⃣ validar saldo suficiente
            if (saldo.SaldoFinal < venta.Total)
                return BadRequest("Saldo insuficiente en caja");

            // 4️⃣ impactar saldo
            saldo.SaldoFinal -= venta.Total;


            // 6️⃣ eliminar venta
            _context.Ventas.Remove(venta);

            await _context.SaveChangesAsync();
            return Ok();
        }




        // PUT api/ventas/{id}/comentario
        [HttpPut("{id}/comentario")]
        public async Task<IActionResult> ActualizarComentario(int id, [FromBody] ComentarioRequest body)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta == null)
                return NotFound("Venta no encontrada");

            venta.Comentario = body.Comentario;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("formas-pago")]
        public IActionResult GetFormasPago()
        {
            var valores = Enum.GetValues(typeof(FormaPago))
                .Cast<FormaPago>()
                .Select(fp => new
                {
                    id = (int)fp,
                    nombre = fp.ToString()
                });

            return Ok(valores);
        }

        // ------------------------------------------------------
        // POST: Registrar nueva venta
        // ------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> CrearVenta([FromBody] VentaRequest model)
        {
            if (model == null || model.Items == null || !model.Items.Any())
                return BadRequest("Los datos de la venta son inválidos.");

            // 1️⃣ Buscar caja abierta
            var caja = await _context.Cajas
                .Include(c => c.Saldos)
                .FirstOrDefaultAsync(c => !c.Cerrada);

            if (caja == null)
                return BadRequest("No hay una caja abierta.");

            using var tx = await _context.Database.BeginTransactionAsync();

            decimal totalCalculado = 0;

            var venta = new Venta
            {
                VendedorId = model.VendedorId,
                FormaPago = model.FormaPago,
                Comentario = model.Comentario,
                CajaId = caja.Id
            };

            foreach (var item in model.Items)
            {
                var producto = await _context.Productos
                    .FirstOrDefaultAsync(p => p.Id == item.ProductoId);

                if (producto == null)
                    return BadRequest($"El producto con id {item.ProductoId} no existe.");

                var precioVigente = await _context.PreciosProducto
                    .Where(p => p.ProductoId == producto.Id && p.FechaHasta == null)
                    .Select(p => p.Precio)
                    .FirstOrDefaultAsync();

                if (precioVigente <= 0)
                    return BadRequest($"El producto {producto.Nombre} no tiene precio vigente.");

                decimal precioUnitario;

                // 👉 si viene precio manual, usarlo
                if (item.PrecioUnitario.HasValue)
                    precioUnitario = item.PrecioUnitario.Value;
                else
                    precioUnitario = precioVigente;

                var subtotal = precioUnitario * item.Cantidad;
                totalCalculado += subtotal;

                venta.Items.Add(new VentaItem
                {
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = precioUnitario,
                    Subtotal = subtotal
                });
            }

            venta.Total = totalCalculado;

            // 2️⃣ Impactar saldo
            var saldo = caja.Saldos.FirstOrDefault(s => s.FormaPago == model.FormaPago);

            if (saldo == null)
                return BadRequest("La caja no tiene saldo configurado para esta forma de pago.");

            saldo.SaldoFinal += totalCalculado;

            _context.Ventas.Add(venta);

            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return Ok(new
            {
                mensaje = "Venta registrada correctamente",
                venta.Id,
                Total = venta.Total
            });
        }

    }
}
