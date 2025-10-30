using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Ejemplo2DataBaseFirst.Models;

public partial class Ejemplo2databasefirstContext : DbContext
{
    public Ejemplo2databasefirstContext()
    {
    }

    public Ejemplo2databasefirstContext(DbContextOptions<Ejemplo2databasefirstContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alumno> Alumnos { get; set; }

    public virtual DbSet<Nota> Notas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=ejemplo2databasefirst;user=root;password=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("11.5.2-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_uca1400_spanish_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Alumno>(entity =>
        {
            entity.HasKey(e => e.IdAlumno).HasName("PRIMARY");

            entity.ToTable("alumnos");

            entity.Property(e => e.IdAlumno).HasColumnType("int(11)");
            entity.Property(e => e.Edad).HasColumnType("int(11)");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasDefaultValueSql("'0'")
                .UseCollation("utf8mb4_spanish_ci");
        });

        modelBuilder.Entity<Nota>(entity =>
        {
            entity.HasKey(e => e.IdNota).HasName("PRIMARY");

            entity.ToTable("notas");

            entity.HasIndex(e => e.IdAlumno, "FK__alumnos");

            entity.Property(e => e.IdNota).HasColumnType("int(11)");
            entity.Property(e => e.Dia).HasMaxLength(50);
            entity.Property(e => e.IdAlumno).HasColumnType("int(11)");
            entity.Property(e => e.NotaCarrera)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)");
            entity.Property(e => e.NotaSalto)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)");

            entity.HasOne(d => d.IdAlumnoNavigation).WithMany(p => p.Nota)
                .HasForeignKey(d => d.IdAlumno)
                .HasConstraintName("FK__alumnos");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
