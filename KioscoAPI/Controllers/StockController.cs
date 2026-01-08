using KioscoAPI.Data;
using KioscoAPI.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KioscoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StockController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Stock
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StockDto>>> GetStock()
        {
            // Obtener todas las compras
            var compras = await _context.Compras
                .Include(c => c.Items)
                .ThenInclude(i => i.Producto)
                .ToListAsync();

            // Obtener todas las ventas
            var ventas = await _context.Ventas
                .Include(v => v.Items)
                .ThenInclude(i => i.Producto)
                .ToListAsync();

            // Crear un diccionario de stock por producto
            var stockDict = new Dictionary<int, StockDto>();

            // Sumar compras
            foreach (var compra in compras)
            {
                foreach (var item in compra.Items)
                {
                    if (!stockDict.ContainsKey(item.ProductoId))
                    {
                        stockDict[item.ProductoId] = new StockDto
                        {
                            ProductoId = item.ProductoId,
                            Nombre = item.Producto.Nombre,
                            Stock = 0
                        };
                    }
                    stockDict[item.ProductoId].Stock += item.Cantidad;
                }
            }

            // Restar ventas
            foreach (var venta in ventas)
            {
                foreach (var item in venta.Items)
                {
                    if (!stockDict.ContainsKey(item.ProductoId))
                    {
                        stockDict[item.ProductoId] = new StockDto
                        {
                            ProductoId = item.ProductoId,
                            Nombre = item.Producto.Nombre,
                            Stock = 0
                        };
                    }
                    stockDict[item.ProductoId].Stock -= item.Cantidad;
                }
            }

            // Devolver listado
            return stockDict.Values.OrderBy(s => s.Nombre).ToList();
        }
    }
}
