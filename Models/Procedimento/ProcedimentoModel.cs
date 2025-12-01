using System;
using System.Text.Json.Serialization;

namespace AtendimentoSemPapel.WebApi.Models.Procedimento
{
    public class ProcedimentoModel
    {
        [JsonPropertyName("cd_externo")]
        public string cd_externo { get; set; }

        [JsonPropertyName("ds_externo")]
        public string ds_externo { get; set; }
 
    }
}
