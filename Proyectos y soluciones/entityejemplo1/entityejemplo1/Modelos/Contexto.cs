using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace entityejemplo1.Modelos;

public partial class Contexto : DbContext
{
    public Contexto()
    {
    }

    public Contexto(DbContextOptions<Contexto> options)
        : base(options)
    {
    }

    public virtual DbSet<Tabla1> Tabla1s { get; set; }

    public virtual DbSet<Tabla2> Tabla2s { get; set; }

    public virtual DbSet<Tabla3> Tabla3s { get; set; }

    public virtual DbSet<Tabla34> Tabla34s { get; set; }

    public virtual DbSet<Tabla4> Tabla4s { get; set; }

    public virtual DbSet<Tabla5> Tabla5s { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=entityejemplo1;user=root;password=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("11.5.2-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb3_spanish_ci")
            .HasCharSet("utf8mb3");

        modelBuilder.Entity<Tabla1>(entity =>
        {
            entity.HasKey(e => e.Idtabla1).HasName("PRIMARY");

            entity.ToTable("tabla1");

            entity.Property(e => e.Idtabla1)
                .HasColumnType("int(11)")
                .HasColumnName("idtabla1");
            entity.Property(e => e.Campo1)
                .HasMaxLength(50)
                .HasDefaultValueSql("'0'")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(50)
                .HasDefaultValueSql("'0'")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(50)
                .HasDefaultValueSql("'0'")
                .HasColumnName("campo3");
        });

        modelBuilder.Entity<Tabla2>(entity =>
        {
            entity.HasKey(e => e.Idtabla2).HasName("PRIMARY");

            entity.ToTable("tabla2");

            entity.HasIndex(e => e.Idtabla1, "FK_tabla2_tabla1");

            entity.Property(e => e.Idtabla2)
                .HasColumnType("int(11)")
                .HasColumnName("idtabla2");
            entity.Property(e => e.Campo1tabla2)
                .HasColumnType("int(11)")
                .HasColumnName("campo1tabla2");
            entity.Property(e => e.Campo2tabla2)
                .HasMaxLength(50)
                .HasColumnName("campo2tabla2");
            entity.Property(e => e.Idtabla1)
                .HasColumnType("int(11)")
                .HasColumnName("idtabla1");

            entity.HasOne(d => d.Idtabla1Navigation).WithMany(p => p.Tabla2s)
                .HasForeignKey(d => d.Idtabla1)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tabla2_tabla1");
        });

        modelBuilder.Entity<Tabla3>(entity =>
        {
            entity.HasKey(e => e.Idtabla3).HasName("PRIMARY");

            entity.ToTable("tabla3");

            entity.Property(e => e.Idtabla3)
                .HasColumnType("int(11)")
                .HasColumnName("idtabla3");
            entity.Property(e => e.Columna1tabla3)
                .HasColumnType("int(11)")
                .HasColumnName("columna1tabla3");
            entity.Property(e => e.Columna2tabla3)
                .HasColumnType("int(11)")
                .HasColumnName("columna2tabla3");
        });

        modelBuilder.Entity<Tabla34>(entity =>
        {
            entity.HasKey(e => e.IdTabla34).HasName("PRIMARY");

            entity.ToTable("tabla3-4");

            entity.HasIndex(e => e.IdTabla3, "FK_tabla3-4_tabla3");

            entity.HasIndex(e => e.IdTabla4, "FK_tabla3-4_tabla4");

            entity.Property(e => e.IdTabla34)
                .HasColumnType("int(11)")
                .HasColumnName("idTabla3-4");
            entity.Property(e => e.Campo1tabla34).HasColumnName("campo1tabla3-4");
            entity.Property(e => e.IdTabla3)
                .HasColumnType("int(11)")
                .HasColumnName("idTabla3");
            entity.Property(e => e.IdTabla4)
                .HasColumnType("int(11)")
                .HasColumnName("idTabla4");

            entity.HasOne(d => d.IdTabla3Navigation).WithMany(p => p.Tabla34s)
                .HasForeignKey(d => d.IdTabla3)
                .HasConstraintName("FK_tabla3-4_tabla3");

            entity.HasOne(d => d.IdTabla4Navigation).WithMany(p => p.Tabla34s)
                .HasForeignKey(d => d.IdTabla4)
                .HasConstraintName("FK_tabla3-4_tabla4");
        });

        modelBuilder.Entity<Tabla4>(entity =>
        {
            entity.HasKey(e => e.Idtabla4).HasName("PRIMARY");

            entity.ToTable("tabla4");

            entity.Property(e => e.Idtabla4)
                .HasColumnType("int(11)")
                .HasColumnName("idtabla4");
            entity.Property(e => e.Columna1tabla4)
                .HasMaxLength(50)
                .HasColumnName("columna1tabla4");
            entity.Property(e => e.Columna2tabla4)
                .HasColumnType("datetime")
                .HasColumnName("columna2tabla4");
        });

        modelBuilder.Entity<Tabla5>(entity =>
        {
            entity.HasKey(e => e.Idtabla5).HasName("PRIMARY");

            entity.ToTable("tabla5");

            entity.HasIndex(e => e.IdTabla5Reflexivo, "FK_tabla5_tabla5");

            entity.Property(e => e.Idtabla5)
                .HasColumnType("int(11)")
                .HasColumnName("idtabla5");
            entity.Property(e => e.Columna1tabla5)
                .HasDefaultValueSql("'0'")
                .HasColumnType("tinyint(4)")
                .HasColumnName("columna1tabla5");
            entity.Property(e => e.Columna2tabla5)
                .HasColumnType("json")
                .HasColumnName("columna2tabla5");
            entity.Property(e => e.IdTabla5Reflexivo)
                .HasColumnType("int(11)")
                .HasColumnName("idTabla5Reflexivo");

            entity.HasOne(d => d.IdTabla5ReflexivoNavigation).WithMany(p => p.InverseIdTabla5ReflexivoNavigation)
                .HasForeignKey(d => d.IdTabla5Reflexivo)
                .HasConstraintName("FK_tabla5_tabla5");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
