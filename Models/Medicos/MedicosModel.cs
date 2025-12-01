using System.Text.Json.Serialization;

namespace AtendimentoSemPapel.WebApi.Models.Medicos
{
    public class MedicosModel
    {
        [JsonPropertyName("Staff")]
        public bool Staff { get; set; }

        [JsonPropertyName("Cpf")]
        public string Cpf { get; set; }

        [JsonPropertyName("Uf")]
        public string Uf { get; set; }

        [JsonPropertyName("Crm")]
        public string Crm { get; set; }

        [JsonPropertyName("Nome")]
        public string Nome { get; set; }

        [JsonPropertyName("FlagAtende")]
        public bool FlagAtende { get; set; }

        [JsonPropertyName("AtendeTelemed")]
        public char AtendeTelemed { get; set; }
    }
}
