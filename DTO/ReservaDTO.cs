namespace API_CINESENAI.DTO
{
    // ENTRADA: lista de assentos
    public class ReservaCadastroDTO
    {
        public Guid SessaoId { get; set; }
        public List<Guid> AssentoIds { get; set; } = new();
    }

    // Assento dentro da reserva
    public class ReservaAssentoDTO
    {
        public Guid Id { get; set; }
        public string Fileira { get; set; } = null!;
        public byte Numero { get; set; }
    }

    // SAÍDA
    public class ReservaRespostaDTO
    {
        public Guid Id { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CriadoEm { get; set; }
        public decimal PrecoUnitario { get; set; }
        public Guid SessaoId { get; set; }
        public Guid UsuarioId { get; set; }
        public List<ReservaAssentoDTO> Assentos { get; set; } = new();
    }
}
