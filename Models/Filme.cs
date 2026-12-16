using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Filme
{
    public Guid Id { get; set; }

    public string NomeFilme { get; set; } = null!;

    public int DuracaoFilme { get; set; }

    public string GeneroFilme { get; set; } = null!;

    public string? Titulo { get; set; }

    public string? Descricao { get; set; }

    public string? UrlPoster { get; set; }

    public virtual ICollection<Avaliacao> Avaliacao { get; set; } = new List<Avaliacao>();

    public virtual ICollection<Sessoes> Sessoes { get; set; } = new List<Sessoes>();
}
