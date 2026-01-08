using KioscoAPI.Data;
using KioscoAPI.Migrations;
using KioscoAPI.Models;
using KioscoAPI.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace KioscoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComprasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComprasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Compras
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Compra>>> GetCompras()
        {
            return await _context.Compras
                .Include(c => c.Items)        // Items de la compra
                .Include(c => c.Proveedor)    // Proveedor
                .Include(c => c.Usuario)      // Usuario que registró
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();
        }

        // POST: api/Compras
        [HttpPost]
        public async Task<ActionResult<Compra>> CrearCompra([FromBody] CompraDto compraDto)
        {
            // Validaciones básicas
            if (compraDto.Items == null || !compraDto.Items.Any())
                return BadRequest("Debe enviar al menos un producto");

            // Crear entidad Compra
            var compra = new Compra
            {
                Fecha = DateTime.UtcNow,
                ProveedorId = compraDto.ProveedorId,
                Total = compraDto.Total,
                Comentario = compraDto.Comentario,
                UsuarioId = compraDto.UsuarioId,
                Items = compraDto.Items.Select(i => new CompraItem
                {
                    ProductoId = i.ProductoId,
                    Cantidad = i.Cantidad,
                    PrecioCompra = i.PrecioCompra
                }).ToList()
            };

            _context.Compras.Add(compra);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Compra registrada correctamente",
                compra.Id,
                compra.Total
            });
        }

        // GET: api/Compras/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Compra>> GetCompraPorId(int id)
        {
            var compra = await _context.Compras
                .Include(c => c.Items)
                .Include(c => c.Proveedor)
                .Include(c => c.Usuario)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (compra == null)
                return NotFound();

            return compra;
        }
    }
}
