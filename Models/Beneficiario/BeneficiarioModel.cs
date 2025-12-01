using System;
using System.Text.Json.Serialization;

namespace AtendimentoSemPapel.WebApi.Models.Beneficiario
{
    public class BeneficiarioModel
    {
        [JsonPropertyName("cd_titulo")]
        public string cd_titulo { get; set; }

        [JsonPropertyName("sq_beneficiario")]
        public string sq_beneficiario { get; set; }

        [JsonPropertyName("ds_pessoa")]
        public string ds_pessoa { get; set; }

        [JsonPropertyName("linha")]
        public string linha { get; set; }

        [JsonPropertyName("vigencia")]
        public DateTime? vigencia { get; set; }

        [JsonPropertyName("cpf")]
        public string cpf { get; set; }

        [JsonPropertyName("dt_nascimento")]
        public DateTime? dt_nascimento { get; set; }

        [JsonPropertyName("idade")]
        public short idade { get; set; }

        [JsonPropertyName("sexo")]
        public string sexo { get; set; }

        [JsonPropertyName("cd_produto")]
        public char cd_produto { get; set; }

        [JsonPropertyName("cd_linha")]
        public char cd_linha { get; set; }

        [JsonPropertyName("cd_plano")]
        public string cd_plano { get; set; }

        [JsonPropertyName("id_plano")]
        public int id_plano { get; set; }

        [JsonPropertyName("id_beneplano")]
        public int id_beneplano { get; set; }

        [JsonPropertyName("sq_credencial")]
        public string sq_credencial { get; set; }

        [JsonPropertyName("at_dac")]
        public string at_dac { get; set; }

        [JsonPropertyName("fimplano")]
        public DateTime fimplano { get; set; }

        [JsonPropertyName("tipo")]
        public string tipo { get; set; }

        [JsonPropertyName("status")]
        public string status { get; set; }
    }
}
