namespace ProyectoOYE.Models
{
    public class Evento
    {
        public int Id { get; set; }
        public int SalonId { get; set; }
        public string NombreAnfitrion { get; set; } = string.Empty; // Ej: "Boda Brenda y Carlos"
        public DateTime FechaEvento { get; set; }
        public int CapacidadMaximaInvitados { get; set; }
        public string TokenAccesoAnfitrion { get; set; } = string.Empty; // Token único para que el anfitrión entre sin contraseña

        // Relaciones
        public Salon Salon { get; set; } = null!;
        public ICollection<Mesa> Mesas { get; set; } = new List<Mesa>();
        public ICollection<Invitado> Invitados { get; set; } = new List<Invitado>();
    }
}
