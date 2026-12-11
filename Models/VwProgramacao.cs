using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class VwProgramacao
{
    public Guid SessaoId { get; set; }

    public DateTime? Inicio { get; set; }

    public string? Filme { get; set; }

    public string Sala { get; set; } = null!;

    public decimal Preco { get; set; }

    public int? Livres { get; set; }
}
