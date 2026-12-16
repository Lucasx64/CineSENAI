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

    public virtual DbSet<Sessoes> Sessoes { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<VwFaturamento> VwFaturamento { get; set; }

    public virtual DbSet<VwOcupacaoSessoes> VwOcupacaoSessoes { get; set; }

    public virtual DbSet<VwProgramacao> VwProgramacao { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Assento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Assento__3213E83F0D395672");

            entity.HasIndex(e => new { e.Id, e.SalaId }, "UQ__Assento__5DB4B0C2CC027E2B").IsUnique();

            entity.HasIndex(e => new { e.SalaId, e.Fileira, e.Numero }, "UQ__Assento__DCECFA582AAF78CE").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.CriadoEm)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("Criado_em");
            entity.Property(e => e.Fileira).HasMaxLength(3);
            entity.Property(e => e.SalaId).HasColumnName("sala_id");

            entity.HasOne(d => d.Sala).WithMany(p => p.Assento)
                .HasForeignKey(d => d.SalaId)
                .HasConstraintName("FK__Assento__sala_id__6A30C649");
        });

        modelBuilder.Entity<Avaliacao>(entity =>
        {
            entity.HasKey(e => new { e.UsuarioId, e.FilmeId }).HasName("PK__Avaliaca__3364FCCB347A87C4");

            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
            entity.Property(e => e.FilmeId).HasColumnName("filme_id");
            entity.Property(e => e.CriadoEm)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("Criado_em");
            entity.Property(e => e.Nota).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.Filme).WithMany(p => p.Avaliacao)
                .HasForeignKey(d => d.FilmeId)
                .HasConstraintName("FK__Avaliacao__filme__0D7A0286");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Avaliacao)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK__Avaliacao__usuar__0C85DE4D");
        });

        modelBuilder.Entity<Filme>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Filme__3213E83F7FF34408");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Descricao)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.GeneroFilme).HasMaxLength(50);
            entity.Property(e => e.NomeFilme).HasMaxLength(150);
            entity.Property(e => e.Titulo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("titulo");
            entity.Property(e => e.UrlPoster)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Reserva__3213E83F98ADB77A");

            entity.ToTable(tb => tb.HasTrigger("TR_reservas_congela_preco"));

            entity.HasIndex(e => new { e.Id, e.SessaoId, e.Status }, "UQ__Reserva__69963F8634513068").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.CriadoEm)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("Criado_em");
            entity.Property(e => e.PrecoUnitario)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("Preco_Unitario");
            entity.Property(e => e.SessaoId).HasColumnName("sessao_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("pendente");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");

            entity.HasOne(d => d.Sessao).WithMany(p => p.Reserva)
                .HasForeignKey(d => d.SessaoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reserva__sessao___7C4F7684");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Reserva)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reserva__usuario__7B5B524B");
        });

        modelBuilder.Entity<ReservaAssento>(entity =>
        {
            entity.HasKey(e => new { e.ReservaId, e.AssentoId }).HasName("PK__Reserva___A19822B40DF0AE5A");

            entity.ToTable("Reserva_Assento");

            entity.HasIndex(e => new { e.SessaoId, e.AssentoId }, "uq_assento_por_sessao")
                .IsUnique()
                .HasFilter("([Status]<>'cancelada')");

            entity.Property(e => e.ReservaId).HasColumnName("reserva_id");
            entity.Property(e => e.AssentoId).HasColumnName("assento_id");
            entity.Property(e => e.CriadoEm)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("Criado_em");
            entity.Property(e => e.SalaId).HasColumnName("sala_id");
            entity.Property(e => e.SessaoId).HasColumnName("sessao_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("pendente");

            entity.HasOne(d => d.Assento).WithMany(p => p.ReservaAssento)
                .HasPrincipalKey(p => new { p.Id, p.SalaId })
                .HasForeignKey(d => new { d.AssentoId, d.SalaId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reserva_Assento__02FC7413");

            entity.HasOne(d => d.Sessoes).WithMany(p => p.ReservaAssento)
                .HasPrincipalKey(p => new { p.Id, p.SalaId })
                .HasForeignKey(d => new { d.SessaoId, d.SalaId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reserva_Assento__02084FDA");

            entity.HasOne(d => d.Reserva).WithMany(p => p.ReservaAssento)
                .HasPrincipalKey(p => new { p.Id, p.SessaoId, p.Status })
                .HasForeignKey(d => new { d.ReservaId, d.SessaoId, d.Status })
                .HasConstraintName("FK__Reserva_Assento__01142BA1");
        });

        modelBuilder.Entity<Sala>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Sala__3213E83F5E0554FF");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.AssentosPorFileira).HasColumnName("Assentos_por_fileira");
            entity.Property(e => e.CriadoEm)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("Criado_em");
            entity.Property(e => e.Nome).HasMaxLength(50);
            entity.Property(e => e.TotalAssentos).HasColumnName("total_assentos");
        });

        modelBuilder.Entity<Sessoes>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Sessoes__3213E83F576498EF");

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("TR_sessoes_historico_preco");
                    tb.HasTrigger("Tr_sessoes_Sem_Sobrepossicao");
                });

            entity.HasIndex(e => new { e.SalaId, e.DataHora }, "UQ__Sessoes__4E92E3BDED9C4D1E").IsUnique();

            entity.HasIndex(e => new { e.Id, e.SalaId }, "UQ__Sessoes__5DB4B0C2F65AC3C7").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.CriadoEm)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("Criado_em");
            entity.Property(e => e.DataHora).HasColumnName("Data_hora");
            entity.Property(e => e.FilmeId).HasColumnName("filme_id");
            entity.Property(e => e.Fim)
                .HasColumnType("datetime")
                .HasColumnName("fim");
            entity.Property(e => e.Inicio)
                .HasColumnType("datetime")
                .HasColumnName("inicio");
            entity.Property(e => e.Preco).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.SalaId).HasColumnName("sala_id");

            entity.HasOne(d => d.Filme).WithMany(p => p.Sessoes)
                .HasForeignKey(d => d.FilmeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sessoes__filme_i__71D1E811");

            entity.HasOne(d => d.Sala).WithMany(p => p.Sessoes)
                .HasForeignKey(d => d.SalaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sessoes__sala_id__72C60C4A");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuario__3213E83F5D6D794F");

            entity.HasIndex(e => e.EmailUsuario, "UQ__Usuario__59FA3B65C4711D52").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Cargo)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CriadoEm)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("Criado_em");
            entity.Property(e => e.EmailUsuario).HasMaxLength(150);
            entity.Property(e => e.NomeUsuario).HasMaxLength(100);
            entity.Property(e => e.SenhaUsuario).HasMaxLength(255);
        });

        modelBuilder.Entity<VwFaturamento>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_faturamento");

            entity.Property(e => e.DiaVenda).HasColumnName("dia_venda");
            entity.Property(e => e.Filme)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("filme");
            entity.Property(e => e.Ingressos).HasColumnName("ingressos");
            entity.Property(e => e.ReservaId).HasColumnName("reserva_id");
            entity.Property(e => e.Sala)
                .HasMaxLength(50)
                .HasColumnName("sala");
            entity.Property(e => e.Valor)
                .HasColumnType("decimal(19, 2)")
                .HasColumnName("valor");
        });

        modelBuilder.Entity<VwOcupacaoSessoes>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ocupacao_sessoes");

            entity.Property(e => e.Capacidade).HasColumnName("capacidade");
            entity.Property(e => e.Filme)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("filme");
            entity.Property(e => e.Inicio)
                .HasColumnType("datetime")
                .HasColumnName("inicio");
            entity.Property(e => e.Preco)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("preco");
            entity.Property(e => e.Sala)
                .HasMaxLength(50)
                .HasColumnName("sala");
            entity.Property(e => e.SessaoId).HasColumnName("sessao_id");
            entity.Property(e => e.Vendidos).HasColumnName("vendidos");
        });

        modelBuilder.Entity<VwProgramacao>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_programacao");

            entity.Property(e => e.Filme)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("filme");
            entity.Property(e => e.Inicio)
                .HasColumnType("datetime")
                .HasColumnName("inicio");
            entity.Property(e => e.Livres).HasColumnName("livres");
            entity.Property(e => e.Preco)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("preco");
            entity.Property(e => e.Sala)
                .HasMaxLength(50)
                .HasColumnName("sala");
            entity.Property(e => e.SessaoId).HasColumnName("sessao_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
