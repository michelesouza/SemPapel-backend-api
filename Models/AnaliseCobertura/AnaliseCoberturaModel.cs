using System.Text.Json.Serialization;

namespace AtendimentoSemPapel.WebApi.Models.AnaliseCobertura
{
    public class AnaliseCoberturaModel
    {
        [JsonPropertyName("cd_externo")]
        public string Codigo { get; set; }

        [JsonPropertyName("ds_externo")]
        public string Descricao { get; set; }

        [JsonPropertyName("at_ordem")]
        public int? at_ordem { get; set; }

    }
}
