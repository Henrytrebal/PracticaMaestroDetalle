using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Practica2MaestroDetalle.Models;

public partial class GestorPacienteContext : DbContext
{
    public GestorPacienteContext()
    {
    }

    public GestorPacienteContext(DbContextOptions<GestorPacienteContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EstudioMedico> EstudioMedicos { get; set; }

    public virtual DbSet<Genero> Generos { get; set; }

    public virtual DbSet<Paciente> Pacientes { get; set; }

    public virtual DbSet<Pai> Pais { get; set; }

    public virtual DbSet<Resultado> Resultados { get; set; }

   
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EstudioMedico>(entity =>
        {
            entity.HasKey(e => e.IdEstudio).HasName("PK__EstudioM__0C3B43553F6CCD9F");

            entity.ToTable("EstudioMedico");

            entity.Property(e => e.EstudioRealizados).HasMaxLength(50);

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.EstudioMedicos)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EstudioMe__IdPac__403A8C7D");

            entity.HasOne(d => d.IdResultadoNavigation).WithMany(p => p.EstudioMedicos)
                .HasForeignKey(d => d.IdResultado)
                .HasConstraintName("FK__EstudioMe__IdRes__412EB0B6");
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.IdGenero).HasName("PK__Genero__0F83498811376802");

            entity.ToTable("Genero");

            entity.Property(e => e.Sexo).HasMaxLength(20);
        });

        modelBuilder.Entity<Paciente>(entity =>
        {
            entity.HasKey(e => e.IdPaciente).HasName("PK__Paciente__C93DB49B6F3B805F");

            entity.ToTable("Paciente");

            entity.Property(e => e.CodConsulta).HasMaxLength(20);
            entity.Property(e => e.Nombre).HasMaxLength(50);

            entity.HasOne(d => d.IdGeneroNavigation).WithMany(p => p.Pacientes)
                .HasForeignKey(d => d.IdGenero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Paciente__IdGene__3B75D760");

            entity.HasOne(d => d.IdPaisNavigation).WithMany(p => p.Pacientes)
                .HasForeignKey(d => d.IdPais)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Paciente__IdPais__3A81B327");
        });

        modelBuilder.Entity<Pai>(entity =>
        {
            entity.HasKey(e => e.IdPais).HasName("PK__Pais__FC850A7B4F85CE46");

            entity.Property(e => e.Pais).HasMaxLength(20);
        });

        modelBuilder.Entity<Resultado>(entity =>
        {
            entity.HasKey(e => e.IdResultado).HasName("PK__Resultad__DAF71D0B84F8EC32");

            entity.ToTable("Resultado");

            entity.Property(e => e.Resultado1)
                .HasMaxLength(25)
                .HasColumnName("Resultado");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
