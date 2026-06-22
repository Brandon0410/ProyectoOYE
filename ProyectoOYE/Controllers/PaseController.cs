using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoOYE.Data;
using QRCoder;

namespace ProyectoOYE.Controllers
{
    public class PaseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Pase/Ver?id=token-del-invitado
        public async Task<IActionResult> Ver(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound("Boleto no encontrado.");

            // Buscamos al invitado y traemos los datos de su evento y salón
            var invitado = await _context.Invitados
                .Include(i => i.Evento)
                .ThenInclude(e => e.Salon)
                .FirstOrDefaultAsync(i => i.QrCodeToken == id);

            if (invitado == null) return NotFound("Boleto no válido.");

            // Generamos el Código QR en formato Base64 para incrustarlo directo en el HTML
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                // El QR contendrá el token único del invitado para escanearlo en puerta
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(invitado.QrCodeToken, QRCodeGenerator.ECCLevel.Q);
                using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                {
                    byte[] qrCodeImage = qrCode.GetGraphic(10); // 10 es el tamaño de los píxeles
                    ViewBag.QrCodeBase64 = Convert.ToBase64String(qrCodeImage);
                }
            }

            return View(invitado);
        }
    }
}