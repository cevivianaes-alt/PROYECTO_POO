using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CentroEstetico.Infraestructura.Data;
using CentroEstetico.Dominio.Entidades;

namespace CentroEstetico.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly CentroEsteticoDbContext _context;

        public ClientesController(CentroEsteticoDbContext context)
        {
            _context = context;
        }

        // GET: api/clientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            return await _context.Clientes.ToListAsync();
        }

        // POST: api/clientes
        [HttpPost]
        public async Task<ActionResult<Cliente>> CreateCliente(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return Ok(cliente);
        }
    }
}
