using Microsoft.EntityFrameworkCore;

namespace ProyectoOYE.Models
{
    public class Mesa
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public string NumeroONombre { get; set; } = string.Empty; // Ej: "Mesa 1" o "Mesa VIP"
        public int CapacidadAsientos { get; set; }

        // Coordenadas para el mapa interactivo (pueden ser porcentajes o píxeles)
        [Precision(18, 2)]
        public decimal PosicionX { get; set; }
        [Precision(18, 2)]
        public decimal PosicionY { get; set; }

        // Relaciones
        public Evento Evento { get; set; } = null!;
        public ICollection<Invitado> Invitados { get; set; } = new List<Invitado>();
        [Precision(18, 2)]
        public decimal Angulo { get; set; } = 0;
        public TipoMesa Tipo { get; set; }
    }

// Actualiza tu Enum (si lo tienes en este mismo archivo o separado)
public enum TipoMesa
    {
        Redonda = 0,
        Rectangular = 1,
        MediaLuna = 2
    }
}
