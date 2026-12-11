using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Sala
{
    public Guid Id { get; set; }

    public string Nome { get; set; } = null!;

    public int Fileiras { get; set; }

    public int AssentosPorFileira { get; set; }

    public DateTime CriadoEm { get; set; }

    public int? TotalAssentos { get; set; }

    public virtual ICollection<Assento> Assento { get; set; } = new List<Assento>();

    public virtual ICollection<Sessoes> Sessoes { get; set; } = new List<Sessoes>();
}
