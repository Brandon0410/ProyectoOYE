namespace ProyectoOYE.Models
{
    public class Invitado
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public int? MesaId { get; set; } // Nullable: puede no tener mesa asignada aún
        public int? NumeroAsiento { get; set; } // Nullable: asiento específico en esa mesa

        public string NombreCompleto { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty; // Para enviar el QR por WhatsApp
        public int PasesOtorgados { get; set; } = 1; // Cuántos acompañantes incluye su pase

        public EstadoAcompañante Estado { get; set; } = EstadoAcompañante.Pendiente;
        public string QrCodeToken { get; set; } = Guid.NewGuid().ToString(); // Token único para generar el QR
        public DateTime? FechaConfirmacion { get; set; }

        // Relaciones
        public Evento Evento { get; set; } = null!;
        public Mesa? Mesa { get; set; }
    }

    public enum EstadoAcompañante
    {
        Pendiente,
        Confirmado,
        Declinado
    }
}
