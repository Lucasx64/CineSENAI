using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Reserva
{
    public Guid Id { get; set; }

    public string Status { get; set; } = null!;

    public decimal PrecoUnitario { get; set; }

    public DateTime CriadoEm { get; set; }

    public Guid UsuarioId { get; set; }

    public Guid SessaoId { get; set; }

    public virtual ICollection<ReservaAssento> ReservaAssento { get; set; } = new List<ReservaAssento>();

    public virtual Sessoes Sessao { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
