using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class VwFaturamento
{
    public Guid ReservaId { get; set; }

    public DateOnly? DiaVenda { get; set; }

    public string? Filme { get; set; }

    public string Sala { get; set; } = null!;

    public int? Ingressos { get; set; }

    public decimal? Valor { get; set; }
}
