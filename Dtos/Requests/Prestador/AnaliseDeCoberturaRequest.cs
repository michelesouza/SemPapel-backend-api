namespace AtendimentoSemPapel.WebApi.Dtos.Requests.Prestador
{
    public class AnaliseDeCoberturaRequest
    {
        public  string cd_prestador { get; set; }
        public DateTime dt_use { get; set; }
        public string cd_titulo { get; set; }
        public string cd_externo { get; set; }
        public string tp_atendimento { get; set; }
    }
}
