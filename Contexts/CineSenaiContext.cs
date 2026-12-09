using System;
using System.Collections.Generic;
using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Contexts;

public partial class CineSenaiContext : DbContext
{
    public CineSenaiContext(DbContextOptions<CineSenaiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Assento> Assento { get; set; }

    public virtual DbSet<Avaliacao> Avaliacao { get; set; }

    public virtual DbSet<Filme> Filme { get; set; }

    public virtual DbSet<Reserva> Reserva { get; set; }

    public virtual DbSet<ReservaAssento> ReservaAssento { get; set; }

    public virtual DbSet<Sala> Sala { get; set; }

    public virtual DbSet<Sessao> Sessao { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Assento>(entity =>
        {
            entity.HasKey(e => e.IdAssento);

            entity.HasIndex(e => new { e.IdSala, e.Fileira, e.Numero }, "UQ_Assento_Sala_Fileira_Numero").IsUnique();

            entity.Property(e => e.IdAssento).HasColumnName("Id_assento");
            entity.Property(e => e.Fileira)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IdSala).HasColumnName("Id_sala");

            entity.HasOne(d => d.IdSalaNavigation).WithMany(p => p.Assento)
                .HasForeignKey(d => d.IdSala)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assento_Sala");
        });

        modelBuilder.Entity<Avaliacao>(entity =>
        {
            entity.HasKey(e => e.IdAvaliacao);

            entity.Property(e => e.IdAvaliacao).HasColumnName("Id_avaliacao");
            entity.Property(e => e.Comentario)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CriadoEm)
                .HasColumnType("datetime")
                .HasColumnName("Criado_em");
            entity.Property(e => e.IdFilme).HasColumnName("Id_filme");
            entity.Property(e => e.IdUsuario).HasColumnName("Id_usuario");
            entity.Property(e => e.Nota).HasColumnType("decimal(3, 1)");

            entity.HasOne(d => d.IdFilmeNavigation).WithMany(p => p.Avaliacao)
                .HasForeignKey(d => d.IdFilme)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Avaliacao_Filme");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Avaliacao)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Avaliacao_Usuario");
        });

        modelBuilder.Entity<Filme>(entity =>
        {
            entity.HasKey(e => e.IdFilme);

            entity.Property(e => e.IdFilme).HasColumnName("Id_filme");
            entity.Property(e => e.ClassificacaoIndicativa)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Classificacao_indicativa");
            entity.Property(e => e.Descricao)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.DuracaoMinutos).HasColumnName("Duracao_minutos");
            entity.Property(e => e.Genero)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NomeFilme)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Nome_filme");
            entity.Property(e => e.UrlPoster)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("url_poster");
        });

        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.Property(e => e.ReservaId).HasColumnName("reserva_id");
            entity.Property(e => e.CriadoEm)
                .HasPrecision(0)
                .HasColumnName("Criado_em");
            entity.Property(e => e.IdSessao).HasColumnName("Id_sessao");
            entity.Property(e => e.IdUsuario).HasColumnName("Id_usuario");
            entity.Property(e => e.PrecoTotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Preco_total");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.IdSessaoNavigation).WithMany(p => p.Reserva)
                .HasForeignKey(d => d.IdSessao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reserva_Sessao");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Reserva)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reserva_Usuario");
        });

        modelBuilder.Entity<ReservaAssento>(entity =>
        {
            entity.HasKey(e => e.IdReservaAssento);

            entity.ToTable("Reserva_Assento");

            entity.HasIndex(e => new { e.IdReserva, e.IdAssento }, "UQ_Reserva_Assento").IsUnique();

            entity.Property(e => e.IdReservaAssento).HasColumnName("Id_reserva_assento");
            entity.Property(e => e.IdAssento).HasColumnName("Id_assento");
            entity.Property(e => e.IdReserva).HasColumnName("Id_reserva");

            entity.HasOne(d => d.IdAssentoNavigation).WithMany(p => p.ReservaAssento)
                .HasForeignKey(d => d.IdAssento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reserva_Assento_Assento");

            entity.HasOne(d => d.IdReservaNavigation).WithMany(p => p.ReservaAssento)
                .HasForeignKey(d => d.IdReserva)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reserva_Assento_Reserva");
        });

        modelBuilder.Entity<Sala>(entity =>
        {
            entity.HasKey(e => e.IdSala);

            entity.Property(e => e.IdSala).HasColumnName("Id_sala");
            entity.Property(e => e.AssentosPorFileira).HasColumnName("Assentos_por_fileira");
            entity.Property(e => e.NomeSala)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Nome_sala");
            entity.Property(e => e.TotalAssentos).HasColumnName("Total_assentos");
        });

        modelBuilder.Entity<Sessao>(entity =>
        {
            entity.HasKey(e => e.IdSessao);

            entity.Property(e => e.IdSessao).HasColumnName("Id_sessao");
            entity.Property(e => e.Fim).HasPrecision(0);
            entity.Property(e => e.IdFilme).HasColumnName("Id_filme");
            entity.Property(e => e.IdSala).HasColumnName("Id_sala");
            entity.Property(e => e.Inicio).HasPrecision(0);
            entity.Property(e => e.Preco).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdFilmeNavigation).WithMany(p => p.Sessao)
                .HasForeignKey(d => d.IdFilme)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sessao_Filme");

            entity.HasOne(d => d.IdSalaNavigation).WithMany(p => p.Sessao)
                .HasForeignKey(d => d.IdSala)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sessao_Sala");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario);

            entity.HasIndex(e => e.Email, "UQ_Usuario_Email").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("Id_usuario");
            entity.Property(e => e.Cargo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CriadoEm)
                .HasPrecision(0)
                .HasColumnName("Criado_em");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NomeUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Nome_usuario");
            entity.Property(e => e.SenhaHash)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("Senha_hash");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
