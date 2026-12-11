using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Sessoes
{
    public Guid Id { get; set; }

    public Guid FilmeId { get; set; }

    public Guid SalaId { get; set; }

    public decimal Preco { get; set; }

    public DateTime DataHora { get; set; }

    public DateTime CriadoEm { get; set; }

    public DateTime? Inicio { get; set; }

    public DateTime? Fim { get; set; }

    public virtual Filme Filme { get; set; } = null!;

    public virtual ICollection<Reserva> Reserva { get; set; } = new List<Reserva>();

    public virtual ICollection<ReservaAssento> ReservaAssento { get; set; } = new List<ReservaAssento>();

    public virtual Sala Sala { get; set; } = null!;
}
