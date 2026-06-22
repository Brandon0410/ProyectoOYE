using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoOYE.Data;
using ProyectoOYE.Models;

namespace TuProyecto.Controllers
{
    public class AnfitrionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnfitrionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Anfitrion/Dashboard?token=tu-guid-generado
        public async Task<IActionResult> Dashboard(string token)
        {
            // 1. Validamos que el enlace traiga un token
            if (string.IsNullOrEmpty(token))
            {
                return NotFound("Enlace no válido o caducado.");
            }

            // 2. Buscamos el evento asociado a este token e incluimos los datos del salón
            var evento = await _context.Eventos
                .Include(e => e.Salon)
                .FirstOrDefaultAsync(e => e.TokenAccesoAnfitrion == token);

            // 3. Si alguien altera el token en la URL, bloqueamos el acceso
            if (evento == null)
            {
                return NotFound("El evento no existe o el enlace es incorrecto.");
            }

            // 4. Si todo está correcto, mostramos la pantalla al anfitrión
            return View(evento);
        }
        // GET: /Anfitrion/Invitados?token=tu-guid-generado
        public async Task<IActionResult> Invitados(string token)
        {
            if (string.IsNullOrEmpty(token)) return NotFound("Enlace no válido.");

            // Traemos el evento e incluimos la lista de sus invitados actuales
            var evento = await _context.Eventos
                .Include(e => e.Invitados)
                .FirstOrDefaultAsync(e => e.TokenAccesoAnfitrion == token);

            if (evento == null) return NotFound("El evento no existe.");

            return View(evento);
        }

        // POST: /Anfitrion/AgregarInvitado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgregarInvitado(string token, string nombreCompleto, string telefono, int pasesOtorgados)
        {
            var evento = await _context.Eventos
                .Include(e => e.Invitados)
                .FirstOrDefaultAsync(e => e.TokenAccesoAnfitrion == token);

            if (evento == null) return NotFound();

            // Regla de Negocio: Validar que no sobrepase la capacidad contratada del salón
            int totalPasesActuales = evento.Invitados.Sum(i => i.PasesOtorgados);
            if (totalPasesActuales + pasesOtorgados > evento.CapacidadMaximaInvitados)
            {
                TempData["Error"] = $"No puedes agregar {pasesOtorgados} pases. Solo te quedan {evento.CapacidadMaximaInvitados - totalPasesActuales} lugares disponibles.";
                return RedirectToAction(nameof(Invitados), new { token = token });
            }

            var nuevoInvitado = new Invitado
            {
                EventoId = evento.Id,
                NombreCompleto = nombreCompleto,
                Telefono = telefono,
                PasesOtorgados = pasesOtorgados,
                Estado = EstadoAcompañante.Pendiente
            };

            _context.Invitados.Add(nuevoInvitado);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Invitado agregado a la lista.";
            return RedirectToAction(nameof(Invitados), new { token = token });
        }
        // POST: /Anfitrion/EliminarInvitado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarInvitado(string token, int id)
        {
            // Validamos que el evento corresponda al token
            var evento = await _context.Eventos.FirstOrDefaultAsync(e => e.TokenAccesoAnfitrion == token);
            if (evento == null) return NotFound("Enlace no válido.");

            // Buscamos al invitado asegurándonos de que pertenezca a este evento
            var invitado = await _context.Invitados
                .FirstOrDefaultAsync(i => i.Id == id && i.EventoId == evento.Id);

            if (invitado != null)
            {
                _context.Invitados.Remove(invitado);
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Invitado eliminado de la lista.";
            }
            else
            {
                TempData["Error"] = "No se pudo encontrar el invitado a eliminar.";
            }

            return RedirectToAction(nameof(Invitados), new { token = token });
        }
        // GET: /Anfitrion/AsignarMesas?token=tu-guid-generado
        public async Task<IActionResult> AsignarMesas(string token)
        {
            if (string.IsNullOrEmpty(token)) return NotFound("Enlace no válido.");

            // Traemos el evento incluyendo tanto las mesas como los invitados
            var evento = await _context.Eventos
                .Include(e => e.Mesas)
                .Include(e => e.Invitados)
                .FirstOrDefaultAsync(e => e.TokenAccesoAnfitrion == token);

            if (evento == null) return NotFound("El evento no existe.");

            return View(evento);
        }

        // POST: /Anfitrion/VincularInvitado
        [HttpPost]
        public async Task<IActionResult> VincularInvitado([FromBody] PeticionAsignacion peticion)
        {
            // Validamos por seguridad que el invitado pertenezca al evento de este token
            var invitado = await _context.Invitados
                .Include(i => i.Evento)
                .FirstOrDefaultAsync(i => i.Id == peticion.InvitadoId && i.Evento.TokenAccesoAnfitrion == peticion.Token);

            if (invitado == null) return Json(new { success = false, message = "Invitado no encontrado." });

            // Asignamos el ID de la mesa seleccionada
            invitado.MesaId = peticion.MesaId;
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
    } // <-- Fin de la clase AnfitrionController

    // Clase auxiliar para recibir los datos de JavaScript (Agrégala al final del archivo)
    public class PeticionAsignacion
    {
        public string Token { get; set; } = string.Empty;
        public int InvitadoId { get; set; }
        public int? MesaId { get; set; } // Puede ser nulo si queremos desasignarlo
    }
}