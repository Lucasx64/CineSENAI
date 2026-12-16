namespace API_CINESENAI.DTO
{
    // ENTRADA (POST e PUT): sem Id, porque quem gera Ã© a API
    public class FilmeCadastroDTO
    {
        public string Titulo { get; set; } = null!;
        public string Genero { get; set; } = null!;
        public int DuracaoMinutos { get; set; }
        public string? Descricao { get; set; }
        public string? UrlPoster { get; set; }
    }

    // SAÃDA: o filme sem as listas de avaliaÃ§Ãµes e sessÃµes do Model
    public class FilmeRespostaDTO
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; } = null!;
        public string Genero { get; set; } = null!;
        public int DuracaoMinutos { get; set; }
        public string? Descricao { get; set; }
        public string? UrlPoster { get; set; }
    }
}

