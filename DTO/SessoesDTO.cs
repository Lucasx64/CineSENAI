namespace API_CINESENAI.DTO
{
    public class SessoesDTO
    {
       public DateTime? Fim { get; set; }
       public DateTime? Inicio { get; set; }
       public decimal Preco { get; set; }
       public Guid FilmeId { get; set; }
       public Guid SalaId { get; set; }
    }
}
