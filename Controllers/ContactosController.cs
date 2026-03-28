
using Microsoft.AspNetCore.Mvc;
using ProyectoEjemploMVC.Data;
using Microsoft.EntityFrameworkCore;
using ProyectoEjemploMVC.Models;


namespace ProyectoEjemploMVC.Controllers
{
    [Route("[controller]")]
    public class ContactosController : Controller
    {
        public readonly ApplicationDbContext _context;
        public ContactosController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var contactos = await _context.Contactos.ToListAsync();
            return View(contactos);
        }
        [HttpGet("Crear")]
        public IActionResult Crear()
        {
            return View();
        }
        [HttpPost("Crear")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Contacto contacto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(contacto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(contacto);
        }
        [HttpGet("Editar")]
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var contacto = await _context.Contactos.FirstOrDefaultAsync(c => c.Id == id);
            if (contacto == null)
            {
                return NotFound();
            }

            return View(contacto);
        }
        [HttpPost("Editar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Contacto contacto)
        {
            if (id != contacto.Id)
            {
                return BadRequest();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contacto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContactoExists(contacto.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }

                }
            }
            return View(contacto);
        }
        private bool ContactoExists(int id)
        {
            return _context.Contactos.Any(c => c.Id == id);
        }



        [HttpGet("Detalle")]
        public async Task<IActionResult> Detalle(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var contacto = await _context.Contactos.FirstOrDefaultAsync(c => c.Id == id);
            if (contacto == null)
            {
                return NotFound();
            }

            return View(contacto);
        }

        [HttpGet("Borrar")]
        public async Task<IActionResult> Borrar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var contacto = await _context.Contactos.FirstOrDefaultAsync(c => c.Id == id);
            if (contacto == null)
            {
                return NotFound();
            }

            return View(contacto);
        }

        [HttpPost("Borrar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrar(int id)
        {
            var contacto = await _context.Contactos.FindAsync(id);
            if (contacto != null)
            {
                _context.Contactos.Remove(contacto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
            }
            else
            {
                return NotFound();
            }
            

        }


    }


}