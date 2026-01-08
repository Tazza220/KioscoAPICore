using KioscoAPI.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace KioscoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ConfigController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("branding")]
        public async Task<IActionResult> GetBranding()
        {
            // 🔐 Chequeo de compatibilidad
            if (!await TableExists("AppConfigs"))
            {
                return Ok(new
                {
                    enabled = false
                });
            }

            var config = await _context.AppConfigs.FirstOrDefaultAsync();

            if (config == null)
            {
                return Ok(new
                {
                    enabled = false
                });
            }

            return Ok(new
            {
                enabled = true,
                nombreNegocio = config.NombreNegocio,
                logoSvg = config.LogoSvg,
                colorPrimario = config.ColorPrimario,
                colorSecundario = config.ColorSecundario
            });
        }


        // =============================
        // Helper
        // =============================
        private async Task<bool> TableExists(string tableName)
        {
            var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
            SELECT 1
            FROM INFORMATION_SCHEMA.TABLES
            WHERE TABLE_NAME = @table
        ";
            cmd.Parameters.Add(new SqlParameter("@table", tableName));

            return await cmd.ExecuteScalarAsync() != null;
        }
    }
}
