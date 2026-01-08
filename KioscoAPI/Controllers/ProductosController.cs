using KioscoAPI.Data;
using KioscoAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KioscoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("buscar")]
        public async Task<IActionResult> Buscar([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Ok(new List<object>());

            // Filtramos productos por nombre o código
            var productos = await _context.Productos
                .Where(p => p.Nombre.Contains(query) || p.CodigoBarra.Contains(query))
                .ToListAsync();

            // Para cada producto obtenemos su precio vigente
            var resultado = new List<object>();
            foreach (var p in productos)
            {
                var precioVigente = await _context.PreciosProducto
                    .Where(pr => pr.ProductoId == p.Id)
                    .OrderByDescending(pr => pr.FechaDesde)
                    .Select(pr => pr.Precio)
                    .FirstOrDefaultAsync();

                resultado.Add(new
                {
                    p.Id,
                    p.Nombre,
                    p.CodigoBarra,
                    Precio = precioVigente,
                    p.PrecioVariable
                });
            }

            return Ok(resultado);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _context.Productos.ToListAsync();
            productos.Reverse();
            return Ok(productos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();
            return Ok(producto);
        }

        [HttpGet("codigo/{codigo}")]
        public async Task<IActionResult> GetByCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return BadRequest("El código no puede estar vacío.");

            var producto = await _context.Productos
                .FirstOrDefaultAsync(p => p.CodigoBarra == codigo);

            if (producto == null)
                return NotFound();

            // Obtener precio vigente
            var precioVigente = await _context.PreciosProducto
                .Where(pr => pr.ProductoId == producto.Id)
                .OrderByDescending(pr => pr.FechaDesde)
                .Select(pr => pr.Precio)
                .FirstOrDefaultAsync();

            var resultado = new
            {
                producto.Id,
                producto.Nombre,
                producto.CodigoBarra,
                Precio = precioVigente,
                producto.PrecioVariable
            };

            return Ok(resultado);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Producto model)
        {
            _context.Productos.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Producto model)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            producto.Nombre = model.Nombre;
            producto.CodigoBarra = model.CodigoBarra;

            await _context.SaveChangesAsync();
            return Ok(producto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
