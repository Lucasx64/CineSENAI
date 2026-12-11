using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class ReservaAssento
{
    public Guid ReservaId { get; set; }

    public Guid AssentoId { get; set; }

    public Guid SessaoId { get; set; }

    public Guid SalaId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CriadoEm { get; set; }

    public virtual Assento Assento { get; set; } = null!;

    public virtual Reserva Reserva { get; set; } = null!;

    public virtual Sessoes Sessoes { get; set; } = null!;
}
