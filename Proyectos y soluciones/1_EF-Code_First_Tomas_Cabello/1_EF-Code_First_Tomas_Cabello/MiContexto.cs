using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_EF_Code_First_Tomas_Cabello
{
    public class MiContexto : DbContext
    {
        // DbSet de las tablas
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<Trabajador> Trabajadores { get; set; }
        public DbSet<TrabajadorEmpresa> TrabajadorEmpresas { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<DepartamentoTrabajador> departamentoTrabajadors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql("Server=localhost;Database=1_EF_Code_First;Port=3306;User=root;Password=root;", new MySqlServerVersion(new Version(8, 0, 25)));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relación 1:N de empresa con ventas
            modelBuilder.Entity<Empresa>()
                .HasMany(e => e.MisVentas)
                .WithOne(v => v.MiEmpresa)
                .HasForeignKey(v => v.EmpresaID)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración de la relación N:N entre Trabajador y Empresa con la
            // entidad intermedia TrabajadorEmpresa
            modelBuilder.Entity<TrabajadorEmpresa>()
                .HasKey(cp => new { cp.EmpresaId, cp.TrabajadorId });// Combinación de claves primarias

            // Relación Empresa-TrabajadorEmpresa
            modelBuilder.Entity<TrabajadorEmpresa>()
                .HasOne(cp => cp.Empresa)
                .WithMany(p => p.TrabajadorEmpresas)
                .HasForeignKey(cp => cp.EmpresaId);

            // Relación Trabajador-TrabajadorEmpresa
            modelBuilder.Entity<TrabajadorEmpresa>()
                .HasOne(cp => cp.Trabajador)
                .WithMany(p => p.TrabajadorEmpresas)
                .HasForeignKey(cp => cp.TrabajadorId);

            // Configuración de la relación N:N entre Trabajador y Departamento con la
            // entidad intermedia DepartamentoTrabajador
            modelBuilder.Entity<DepartamentoTrabajador>()
                .HasKey(cp => new { cp.TrabajadorId, cp.DepartamentoId });// Combinación de claves primarias

            // Relación Trabajador-DepartamentoTrabajador
            modelBuilder.Entity<DepartamentoTrabajador>()
                .HasOne(cp => cp.Trabajador)
                .WithMany(p => p.DepartamentoTrabajadors)
                .HasForeignKey(cp => cp.TrabajadorId);

            // Relación Departamento-DepartamentoTrabajador
            modelBuilder.Entity<DepartamentoTrabajador>()
                .HasOne(cp => cp.Departamento)
                .WithMany(p => p.DepartamentoTrabajadors)
                .HasForeignKey(cp => cp.DepartamentoId);

            // Configuración de la relación reflexiva (Departamento tiene un departamentoPadre y puede tener departamentosHijos)
            modelBuilder.Entity<Departamento>()
                .HasOne(e => e.DepartamentoPadre) // Un empleado tiene un Supervisor (que es otro empleado)
                .WithMany(e => e.DepartamentosHijos) // Un departamento puede tener muchos departamentosHijo
                .HasForeignKey(e => e.DepartamentoPadreId)// La clave foránea es DepartamentoPadreId
                .OnDelete(DeleteBehavior.SetNull); // Si se elimina un departamentoPadre, se establece el departamentoPadre de los departamentosHijo a null

            base.OnModelCreating(modelBuilder);
        }
    }
}
