using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoOYE.Data;
using ProyectoOYE.Models;

namespace ProyectoOYE.Controllers
{
    [Authorize]
    public class EscanerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EscanerController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Escaner/Index/5 (El ID del evento)
        public async Task<IActionResult> Index(int id)
        {
            var usuarioActual = await _userManager.GetUserAsync(User);

            // Validamos que el evento exista y pertenezca al salón que inició sesión
            var evento = await _context.Eventos
                .FirstOrDefaultAsync(e => e.Id == id && e.SalonId == usuarioActual.SalonId);

            if (evento == null) return NotFound("Evento no encontrado o acceso denegado.");

            return View(evento);
        }

        // POST: /Escaner/ProcesarAcceso (Llamado por JavaScript cuando la cámara lee el QR)
        [HttpPost]
        public async Task<IActionResult> ProcesarAcceso([FromBody] PeticionEscaneo peticion)
        {
            var usuarioActual = await _userManager.GetUserAsync(User);

            // Buscamos al invitado por el Token del QR y nos aseguramos de que sea del evento correcto
            var invitado = await _context.Invitados
                .Include(i => i.Mesa)
                .Include(i => i.Evento)
                .FirstOrDefaultAsync(i => i.QrCodeToken == peticion.Token && i.EventoId == peticion.EventoId);

            if (invitado == null)
            {
                return Json(new { success = false, message = "Boleto INVÁLIDO o no pertenece a este evento." });
            }

            // Validamos que no se intenten colar con un boleto ya usado
            if (invitado.Estado == EstadoAcompañante.Confirmado)
            {
                return Json(new { success = false, message = $"¡ALERTA! Este boleto ya fue escaneado. Invitado: {invitado.NombreCompleto}" });
            }

            // Si todo está bien, actualizamos el estado a Confirmado (Asistió)
            invitado.Estado = EstadoAcompañante.Confirmado;
            await _context.SaveChangesAsync();

            // Devolvemos los datos para mostrarlos en la pantalla del cadenero
            return Json(new
            {
                success = true,
                nombre = invitado.NombreCompleto,
                pases = invitado.PasesOtorgados,
                mesa = invitado.MesaId.HasValue ? invitado.Mesa.NumeroONombre : "Sin asignar"
            });
        }
    }

    // Clase auxiliar para recibir los datos desde JavaScript
    public class PeticionEscaneo
    {
        public string Token { get; set; } = string.Empty;
        public int EventoId { get; set; }
    }
}