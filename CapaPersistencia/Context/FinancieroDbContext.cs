using CapaDominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace CapaPersistencia.Context
{
    public class FinancieroDbContext : DbContext
    {
        public FinancieroDbContext(DbContextOptions<FinancieroDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Prestamo> Prestamos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>().ToTable("Cliente");
            modelBuilder.Entity<Usuario>().ToTable("Usuario");
            modelBuilder.Entity<Prestamo>().ToTable("Prestamo");

            // Configuración de Usuario
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(e => e.UsuarioId).HasName("PK_UsuarioId");
                entity.HasIndex(e => e.UsuarioNombre).IsUnique().HasDatabaseName("UK_UsuarioNombre");
                entity.HasIndex(e => e.UsuarioEmail).IsUnique().HasDatabaseName("UK_UsuarioEmail");

                entity.Property(e => e.UsuarioNombre)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.UsuarioEmail)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.UsuarioContrasena)
                    .IsRequired()
                    .HasMaxLength(255);
                entity.Property(e => e.UsuarioRol)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue("Analista");
                entity.Property(e => e.UsuarioEstaActivo)
                    .IsRequired()
                    .HasDefaultValue(true);
                entity.Property(e => e.UsuarioFechaCreacion)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");
            });

            // Configuración de Cliente
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(e => e.ClienteId).HasName("PK_ClienteId");
                entity.HasIndex(e => e.ClienteNumeroDocumento)
                    .IsUnique()
                    .HasDatabaseName("UK_ClienteNumeroDocumento");

                entity.Property(e => e.ClienteTipoDocumento)
                    .IsRequired()
                    .HasMaxLength(20);
                entity.Property(e => e.ClienteNumeroDocumento)
                    .IsRequired()
                    .HasMaxLength(20);
                entity.Property(e => e.ClienteNombres)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.ClienteApellidos)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.ClienteFechaNacimiento)
                    .IsRequired();
                entity.Property(e => e.ClienteEstadoCivil)
                    .IsRequired()
                    .HasMaxLength(20);
                entity.Property(e => e.ClienteDireccion)
                    .IsRequired()
                    .HasMaxLength(255);
                entity.Property(e => e.ClienteTelefono)
                    .IsRequired()
                    .HasMaxLength(15);
                entity.Property(e => e.ClienteCorreo)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.ClienteCondicionLaboral)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.ClienteNivelIngresos)
                    .IsRequired()
                    .HasPrecision(12, 2);
                entity.Property(e => e.ClienteDatosConyuge)
                    .HasMaxLength(255);
                entity.Property(e => e.ClienteReferencias)
                    .HasMaxLength(500);
                entity.Property(e => e.ClienteObservaciones)
                    .HasMaxLength(500);
                entity.Property(e => e.ClienteEstaActivo)
                    .IsRequired()
                    .HasDefaultValue(true);
                entity.Property(e => e.ClienteFechaRegistro)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");

                // Relación con Usuario
                entity.HasOne(e => e.UsuarioModificador)
                    .WithMany(u => u.ClientesModificados)
                    .HasForeignKey(e => e.ClienteUsuarioModificacion)
                    .HasConstraintName("FK_Cliente_Usuario_UsuarioModificacion")
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Configuración de Prestamo
            modelBuilder.Entity<Prestamo>(entity =>
            {
                entity.HasKey(e => e.PrestamoId).HasName("PK_PrestamoId");

                entity.Property(e => e.PrestamoMonto)
                    .IsRequired()
                    .HasPrecision(12, 2);
                entity.Property(e => e.PrestamoTasaInteres)
                    .IsRequired()
                    .HasPrecision(5, 2);
                entity.Property(e => e.PrestamoPlazoMeses)
                    .IsRequired();
                entity.Property(e => e.PrestamoFechaInicio)
                    .IsRequired();
                entity.Property(e => e.PrestamoFechaFin)
                    .IsRequired();
                entity.Property(e => e.PrestamoEstado)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue("Activo");
                entity.Property(e => e.PrestamoSaldoPendiente)
                    .IsRequired()
                    .HasPrecision(12, 2);
                entity.Property(e => e.PrestamoFechaCreacion)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");

                // Índices
                entity.HasIndex(e => e.PrestamoClienteId)
                    .HasDatabaseName("IX_Prestamo_ClienteId");
                entity.HasIndex(e => e.PrestamoEstado)
                    .HasDatabaseName("IX_Prestamo_Estado");

                // Relación con Cliente
                entity.HasOne(e => e.Cliente)
                    .WithMany(c => c.Prestamos)
                    .HasForeignKey(e => e.PrestamoClienteId)
                    .HasConstraintName("FK_Prestamo_Cliente_ClienteId")
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}