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
        public DbSet<Prestamo> Prestamos { get; set; }
        public DbSet<CuotaPrestamo> CuotasPrestamo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================
            // Usuarios
            // ============================
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");
                entity.HasKey(e => e.UsuarioId).HasName("UsuariosPK");
                entity.HasIndex(e => e.UsuarioNombre)
                      .IsUnique().HasDatabaseName("UsuariosNombreUQ");
                entity.HasIndex(e => e.UsuarioEmail)
                      .IsUnique().HasDatabaseName("UsuariosEmailUQ");

                entity.Property(e => e.UsuarioNombre).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UsuarioEmail).IsRequired().HasMaxLength(100);
                entity.Property(e => e.UsuarioContrasena).IsRequired().HasMaxLength(255);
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

            // ============================
            // Clientes
            // ============================
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("Clientes");
                entity.HasKey(e => e.ClienteId).HasName("ClientesPK");

                entity.HasIndex(e => e.ClienteNumeroDocumento)
                      .IsUnique().HasDatabaseName("ClientesNumeroDocumentoUQ");

                entity.Property(e => e.ClienteTipoDocumento).IsRequired().HasMaxLength(20);
                entity.Property(e => e.ClienteNumeroDocumento).IsRequired().HasMaxLength(20);
                entity.Property(e => e.ClienteNombres).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ClienteApellidos).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ClienteFechaNacimiento).IsRequired();
                entity.Property(e => e.ClienteEstadoCivil).IsRequired().HasMaxLength(20);
                entity.Property(e => e.ClienteDireccion).IsRequired().HasMaxLength(255);
                entity.Property(e => e.ClienteTelefono).IsRequired().HasMaxLength(15);
                entity.Property(e => e.ClienteCorreo).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ClienteCondicionLaboral).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ClienteNivelIngresos).IsRequired().HasPrecision(12, 2);
                entity.Property(e => e.ClienteDatosConyuge).HasMaxLength(255);
                entity.Property(e => e.ClienteReferencias).HasMaxLength(500);
                entity.Property(e => e.ClienteObservaciones).HasMaxLength(500);
                entity.Property(e => e.ClienteEstaActivo).IsRequired().HasDefaultValue(true);
                entity.Property(e => e.ClienteFechaRegistro).IsRequired().HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.UsuarioModificador)
                      .WithMany(u => u.ClientesModificados)
                      .HasForeignKey(e => e.ClienteUsuarioModificacion)
                      .HasConstraintName("ClientesUsuariosFK")
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ============================
            // Prestamos
            // ============================
            modelBuilder.Entity<Prestamo>(entity =>
            {
                entity.ToTable("Prestamos");
                entity.HasKey(e => e.PrestamoId).HasName("PrestamosPK");

                entity.Property(e => e.PrestamoMonto).HasPrecision(12, 2);
                entity.Property(e => e.PrestamoTea).HasPrecision(9, 6);
                entity.Property(e => e.PrestamoSaldoPendiente).HasPrecision(12, 2);
                entity.Property(e => e.PrestamoGarantia).HasMaxLength(200);
                entity.Property(e => e.PrestamoObservaciones).HasMaxLength(500);
                entity.Property(e => e.PrestamoDestinoCredito).HasMaxLength(500);
                entity.Property(e => e.PrestamoFechaRegistro).HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.PrestamoCliente)
                      .WithMany(c => c.Prestamos)
                      .HasForeignKey(e => e.PrestamoClienteId)
                      .HasConstraintName("PrestamosClientesFK");
            });

            // ============================
            // CuotasPrestamo
            // ============================
            modelBuilder.Entity<CuotaPrestamo>(entity =>
            {
                entity.ToTable("CuotasPrestamo");                         
                entity.HasKey(e => e.CuotaPrestamoId).HasName("CuotasPrestamoPK");

                entity.Property(e => e.CuotaPrestamoId).HasColumnName("CuotaPrestamoId");
                entity.Property(e => e.PrestamoId).HasColumnName("CuotaPrestamoPrestamoId");
                entity.Property(e => e.NumeroCuota).HasColumnName("CuotaPrestamoNumero");
                entity.Property(e => e.FechaVencimiento).HasColumnName("CuotaPrestamoFechaVencimiento");
                entity.Property(e => e.SaldoAnterior).HasColumnName("CuotaPrestamoSaldoAnterior");
                entity.Property(e => e.Interes).HasColumnName("CuotaPrestamoInteres");
                entity.Property(e => e.Amortizacion).HasColumnName("CuotaPrestamoAmortizacion");
                entity.Property(e => e.Cuota).HasColumnName("CuotaPrestamoCuota");
                entity.Property(e => e.SaldoPendiente).HasColumnName("CuotaPrestamoSaldoPendiente");
                entity.HasIndex(e => new { e.PrestamoId, e.NumeroCuota })
                      .IsUnique()
                      .HasDatabaseName("CuotasPrestamoPrestamoNumeroUQ");

                entity.Property(e => e.SaldoAnterior).HasPrecision(12, 2);
                entity.Property(e => e.Interes).HasPrecision(12, 2);
                entity.Property(e => e.Amortizacion).HasPrecision(12, 2);
                entity.Property(e => e.Cuota).HasPrecision(12, 2);
                entity.Property(e => e.SaldoPendiente).HasPrecision(12, 2);

                entity.HasOne(e => e.Prestamo)
                      .WithMany(p => p.Cuotas)
                      .HasForeignKey(e => e.PrestamoId)
                      .HasConstraintName("CuotasPrestamoPrestamosFK");
            });
        }



    }
}