using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Assento
{
    public Guid Id { get; set; }

    public string Fileira { get; set; } = null!;

    public byte Numero { get; set; }

    public Guid SalaId { get; set; }

    public DateTime CriadoEm { get; set; }

    public virtual ICollection<ReservaAssento> ReservaAssento { get; set; } = new List<ReservaAssento>();

    public virtual Sala Sala { get; set; } = null!;
}
