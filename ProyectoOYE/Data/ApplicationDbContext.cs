using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectoOYE.Models;
using System.Reflection.Emit;

namespace ProyectoOYE.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        // El constructor recibe las opciones de configuración (como la cadena de conexión)
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Estas propiedades se convertirán en las tablas de tu base de datos
        public DbSet<Salon> Salones { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<Invitado> Invitados { get; set; }

        // Aquí es exactamente donde se coloca tu bloque de código
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relación Salón -> Eventos (Uno a Muchos)
            modelBuilder.Entity<Evento>()
                .HasOne(e => e.Salon)
                .WithMany(s => s.Eventos)
                .HasForeignKey(e => e.SalonId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación Evento -> Mesas (Uno a Muchos)
            modelBuilder.Entity<Mesa>()
                .HasOne(m => m.Evento)
                .WithMany(e => e.Mesas)
                .HasForeignKey(m => m.EventoId)
                .OnDelete(DeleteBehavior.Cascade);
            // Configuración de precisión para las coordenadas de la Mesa
            modelBuilder.Entity<Mesa>()
                .Property(m => m.PosicionX)
                .HasPrecision(18, 4); // 18 dígitos en total, 4 después del punto decimal

            modelBuilder.Entity<Mesa>()
                .Property(m => m.PosicionY)
                .HasPrecision(18, 4);

            // Relación Evento -> Invitados (Uno a Muchos)
            modelBuilder.Entity<Invitado>()
                .HasOne(i => i.Evento)
                .WithMany(e => e.Invitados)
                .HasForeignKey(i => i.EventoId)
                .OnDelete(DeleteBehavior.Restrict); // Evita conflictos de cascada múltiple

            // Relación Mesa -> Invitados (Uno a Muchos, opcional)
            modelBuilder.Entity<Invitado>()
                .HasOne(i => i.Mesa)
                .WithMany(m => m.Invitados)
                .HasForeignKey(i => i.MesaId)
                .OnDelete(DeleteBehavior.SetNull); // Si se borra la mesa, el invitado vuelve a quedar "sin mesa"

            // Indexar el Token del QR para búsquedas instantáneas en la entrada del salón
            modelBuilder.Entity<Invitado>()
                .HasIndex(i => i.QrCodeToken)
                .IsUnique();
        }
    }
}