using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoOYE.Data;
using ProyectoOYE.Models;

namespace ProyectoOYE.Controllers
{
    [Authorize] // Esta etiqueta es magia pura: expulsa a cualquiera que no haya iniciado sesión
    public class EventosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EventosController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Eventos (El panel principal del Salón)
        public async Task<IActionResult> Index()
        {
            // 1. Identificamos quién es el usuario actual
            var usuarioActual = await _userManager.GetUserAsync(User);

            // 2. Traemos de la BD solo los eventos que pertenecen a SU salón
            var eventos = await _context.Eventos
                .Where(e => e.SalonId == usuarioActual.SalonId)
                .OrderBy(e => e.FechaEvento) // Los ordenamos por fecha
                .ToListAsync();

            return View(eventos);
        }

        // GET: Eventos/Crear (Muestra el formulario vacío)
        public IActionResult Crear()
        {
            return View();
        }

        // POST: Eventos/Crear (Recibe y guarda los datos)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("NombreAnfitrion,FechaEvento,CapacidadMaximaInvitados")] Evento evento)
        {
            // 1. Limpiamos los errores de navegación y campos que llenaremos manualmente
            ModelState.Remove("Salon");
            ModelState.Remove("TokenAccesoAnfitrion");
            ModelState.Remove("Mesas");
            ModelState.Remove("Invitados");

            if (ModelState.IsValid)
            {
                var usuarioActual = await _userManager.GetUserAsync(User);

                // 2. Asignamos el evento al salón del usuario que está logueado
                evento.SalonId = usuarioActual.SalonId.Value;

                // 3. Generamos el Token único para que el anfitrión acceda sin contraseña
                evento.TokenAccesoAnfitrion = Guid.NewGuid().ToString();

                // 4. Guardamos en base de datos
                _context.Add(evento);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // Si llega aquí, significa que falló alguna validación real (ej. capacidad sin llenar)
            return View(evento);
        }
        // GET: /Eventos/Croquis/5
        public async Task<IActionResult> Croquis(int id)
        {
            var usuarioActual = await _userManager.GetUserAsync(User);

            // Traemos el evento y sus mesas actuales
            var evento = await _context.Eventos
                .Include(e => e.Mesas)
                .FirstOrDefaultAsync(e => e.Id == id && e.SalonId == usuarioActual.SalonId);

            if (evento == null) return NotFound();

            return View(evento);
        }

        // POST: /Eventos/GuardarCroquis
        [HttpPost]
        public async Task<IActionResult> GuardarCroquis([FromBody] PeticionCroquis peticion)
        {
            var evento = await _context.Eventos
                .Include(e => e.Mesas)
                .FirstOrDefaultAsync(e => e.Id == peticion.EventoId);

            if (evento == null) return BadRequest("Evento no encontrado");

            // Para este MVP, si el salón rediseña el mapa, borramos las mesas anteriores 
            // (Los invitados asignados a ellas quedarán con MesaId = null gracias a nuestra regla SetNull)
            _context.Mesas.RemoveRange(evento.Mesas);

            // Guardamos las nuevas posiciones
            foreach (var mesa in peticion.Mesas)
            {
                _context.Mesas.Add(new Mesa
                {
                    EventoId = peticion.EventoId,
                    NumeroONombre = mesa.Nombre,
                    CapacidadAsientos = mesa.Capacidad,
                    PosicionX = mesa.Left,
                    PosicionY = mesa.Top,
                    Angulo = mesa.Angulo, // <--- Guardamos el ángulo
                    Tipo = mesa.Tipo
                });
            }


            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    } // <-- Aquí termina la clase EventosController
    
    public class PeticionCroquis
    {
        public int EventoId { get; set; }
        public List<MesaDto> Mesas { get; set; } = new List<MesaDto>();
    }

    // 1. Actualiza el DTO al final del archivo
    public class MesaDto
    {
        public string Nombre { get; set; } = string.Empty;
        public int Capacidad { get; set; }
        public decimal Left { get; set; }
        public decimal Top { get; set; }
        public decimal Angulo { get; set; } // <--- Nueva propiedad
        public TipoMesa Tipo { get; set; }
    }
}