using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Avaliacao
{
    public Guid UsuarioId { get; set; }

    public Guid FilmeId { get; set; }

    public decimal Nota { get; set; }

    public string? Comentario { get; set; }

    public DateTime CriadoEm { get; set; }

    public virtual Filme Filme { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
