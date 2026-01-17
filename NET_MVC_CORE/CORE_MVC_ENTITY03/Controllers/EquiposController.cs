using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CORE_MVC_ENTITY03.Data;
using CORE_MVC_ENTITY03.Models;

namespace CORE_MVC_ENTITY03.Controllers
{
    public class EquiposController : Controller
    {
        private readonly AplicationDbContext _context;

        public EquiposController(AplicationDbContext context)
        {
            _context = context;
        }

        // GET: Equipos
        public async Task<IActionResult> Index()
        {
            var aplicationDbContext = _context.equipo.Include(e => e.categoria).Include(e => e.departamento);
            return View(await aplicationDbContext.ToListAsync());
        }

        // GET: Equipos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipo = await _context.equipo
                .Include(e => e.categoria)
                .Include(e => e.departamento)
                .FirstOrDefaultAsync(m => m.id == id);
            if (equipo == null)
            {
                return NotFound();
            }

            return View(equipo);
        }

        // GET: Equipos/Create
        public IActionResult Create()
        {
            ViewData["categoriaId"] = new SelectList(_context.categoria, "id", "nombre");
            ViewData["depatamentoId"] = new SelectList(_context.departamento, "id", "nombre");
            return View();
        }

        // POST: Equipos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,clave,nombre,categoriaId,depatamentoId,fecha_registro,descripcion")] Equipo equipo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(equipo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["categoriaId"] = new SelectList(_context.categoria, "id", "nombre", equipo.categoriaId);
            ViewData["depatamentoId"] = new SelectList(_context.departamento, "id", "nombre", equipo.depatamentoId);
            return View(equipo);
        }

        // GET: Equipos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipo = await _context.equipo.FindAsync(id);
            if (equipo == null)
            {
                return NotFound();
            }
            ViewData["categoriaId"] = new SelectList(_context.categoria, "id", "nombre", equipo.categoriaId);
            ViewData["depatamentoId"] = new SelectList(_context.departamento, "id", "nombre", equipo.depatamentoId);
            return View(equipo);
        }

        // POST: Equipos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,clave,nombre,categoriaId,depatamentoId,fecha_registro,descripcion")] Equipo equipo)
        {
            if (id != equipo.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(equipo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EquipoExists(equipo.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["categoriaId"] = new SelectList(_context.categoria, "id", "nombre", equipo.categoriaId);
            ViewData["depatamentoId"] = new SelectList(_context.departamento, "id", "nombre", equipo.depatamentoId);
            return View(equipo);
        }

        // GET: Equipos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipo = await _context.equipo
                .Include(e => e.categoria)
                .Include(e => e.departamento)
                .FirstOrDefaultAsync(m => m.id == id);
            if (equipo == null)
            {
                return NotFound();
            }

            return View(equipo);
        }

        // POST: Equipos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipo = await _context.equipo.FindAsync(id);
            if (equipo != null)
            {
                _context.equipo.Remove(equipo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EquipoExists(int id)
        {
            return _context.equipo.Any(e => e.id == id);
        }
    }
}
