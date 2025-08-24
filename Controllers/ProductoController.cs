using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Probando_Api_Rest.Data;
using Probando_Api_Rest.Models;

namespace Probando_Api_Rest.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class ProductoController : ControllerBase
    {
        public readonly AppDbContext _context;

        public ProductoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> Get() 
        { 
            return await _context.Producto.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> Get(int id) 
        { 
            var producto = await _context.Producto.FindAsync(id);
            if (producto == null) { return NotFound(); }
            return Ok(producto);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Producto prod) 
        {
            if (prod == null) { return NotFound();}
            _context.Producto.Add(prod);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Producto actualizado) 
        {
            var prod = await _context.Producto.FindAsync(id);
            if (prod == null) { return NotFound(); };
            prod.Nombre = actualizado.Nombre;
            prod.Precio = actualizado.Precio;
            await _context.SaveChangesAsync();
            return Ok(prod);

        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id) 
        {
            var prod = await _context.Producto.FindAsync(id);
            if (prod == null) { return NotFound(); }
            _context.Producto.Remove(prod);
            await _context.SaveChangesAsync();
            return Ok("Se elimino el producto");
        }
    }
}
