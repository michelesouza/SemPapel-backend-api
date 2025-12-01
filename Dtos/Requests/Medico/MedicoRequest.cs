namespace AtendimentoSemPapel.WebApi.Dtos.Requests.Medico
{
    public class MedicoRequest
    {
        public string? Cpf { get; set; }
        public string SiglaUF { get; set; }
        public string? Crm { get; set; }
        public string? Nome { get; set; }
    }
}
