using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiClientesEF.Data;
using ApiClientesEF.Models;

namespace ApiClientesEF.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Inyección del DbContext (EF Core + Pomelo)
        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

  
        // CREATE
        // POST: api/clientes
 
        [HttpPost]
        public async Task<IActionResult> CrearCliente([FromBody] Cliente cliente)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return Ok(cliente);
        }


        // READ (todos)
        // GET: api/clientes
   
        [HttpGet]
        public async Task<IActionResult> ObtenerClientes()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return Ok(clientes);
        }

        // READ (por id)
        // GET: api/clientes/5
 
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
                return NotFound("Cliente no encontrado");

            return Ok(cliente);
        }

  
        // UPDATE
        // PUT: api/clientes/5
   
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCliente(int id, [FromBody] Cliente cliente)
        {
            if (id != cliente.Id)
                return BadRequest("El ID no coincide");

            var clienteDB = await _context.Clientes.FindAsync(id);

            if (clienteDB == null)
                return NotFound("Cliente no encontrado");

            clienteDB.Nombre = cliente.Nombre;
            clienteDB.Email = cliente.Email;
            clienteDB.Telefono = cliente.Telefono;

            await _context.SaveChangesAsync();
            return Ok(clienteDB);
        }

  
        // DELETE
        // DELETE: api/clientes/5
 
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
                return NotFound("Cliente no encontrado");

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return Ok("Cliente eliminado correctamente");
        }
    }
}
