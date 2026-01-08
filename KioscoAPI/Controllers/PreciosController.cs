using KioscoAPI.Data;
using KioscoAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KioscoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreciosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PreciosController(AppDbContext context)
        {
            _context = context;
        }

        // Obtener precio vigente
        [HttpGet("actual/{productoId}")]
        public async Task<IActionResult> GetPrecioActual(int productoId)
        {
            var precio = await _context.PreciosProducto
                .Where(p => p.ProductoId == productoId && p.FechaHasta == null)
                .FirstOrDefaultAsync();

            if (precio == null) return NotFound("El producto no tiene precio vigente.");
            return Ok(precio);
        }

        // Historial completo
        [HttpGet("historial/{productoId}")]
        public async Task<IActionResult> GetHistorial(int productoId)
        {
            var historial = await _context.PreciosProducto
                .Where(p => p.ProductoId == productoId)
                .OrderByDescending(p => p.FechaDesde)
                .ToListAsync();

            return Ok(historial);
        }

        // Remarcar
        [HttpPost("remarcar")]
        public async Task<IActionResult> RemarcarPrecio(int productoId, decimal nuevoPrecio)
        {
            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null) return NotFound("Producto inexistente.");

            // Cerrar precio actual
            var precioActual = await _context.PreciosProducto
                .Where(p => p.ProductoId == productoId && p.FechaHasta == null)
                .FirstOrDefaultAsync();

            if (precioActual != null)
            {
                precioActual.FechaHasta = DateTime.Now;
            }

            // Crear nuevo precio
            var nuevo = new PrecioProducto
            {
                ProductoId = productoId,
                Precio = nuevoPrecio,
                FechaDesde = DateTime.Now,
                FechaHasta = null
            };

            _context.PreciosProducto.Add(nuevo);
            await _context.SaveChangesAsync();

            return Ok(nuevo);
        }
    }
}
