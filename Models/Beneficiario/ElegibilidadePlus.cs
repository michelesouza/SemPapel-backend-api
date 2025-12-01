namespace AtendimentoSemPapel.WebApi.Models.Beneficiario
{
    public class ElegibilidadePlus : Elegibilidade
    {
        public string? ve_nr_documento { get; set; }
        public string? ve_tp_documento { get; set; }
    }
}
