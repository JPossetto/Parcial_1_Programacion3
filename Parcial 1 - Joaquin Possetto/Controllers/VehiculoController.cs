using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parcial_1___Joaquin_Possetto.Data;
using Parcial_1___Joaquin_Possetto.Models;


namespace Parcial_1___Joaquin_Possetto.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly AppDbContext _context;

        public VehiculoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Vehiculo/Index
        public async Task<IActionResult> Index()
        {
            var vehiculos = await _context.Vehiculos
                .OrderBy(v => v.Patente)
                .ToListAsync();
            return View(vehiculos);
        }

        // GET: /Vehiculo/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Vehiculo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Patente,TipoVehiculo,Anio,NombreDuenio")] Vehiculo vehiculo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vehiculo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(vehiculo);
        }

        // GET: /Vehiculo/PorTipo
        public async Task<IActionResult> PorTipo()
        {
            var resultado = await _context.Vehiculos
                .GroupBy(v => v.TipoVehiculo)
                .Select(g => new VehiculosPorTipoDTO
                {
                    Tipo = g.Key,
                    Cantidad = g.Count()
                })
                .ToListAsync();

            return View(resultado);
        }
    }
}