using System.Text.Json.Serialization;

namespace AtendimentoSemPapel.WebApi.Models.Prestador
{
    public class PrestadorModels
    { 
        [JsonPropertyName("cd_prestador")]
        public string CdPrestador { get; set; }

        [JsonPropertyName("ds_acentuado")]
        public string DsAcentuado { get; set; }

        [JsonPropertyName("dc_cgc_cpf")]
        public string DcCgcCpf { get; set; }

        [JsonPropertyName("sr_endcobranca")]
        public int SrEndCobranca { get; set; }

        [JsonPropertyName("ds_endereco")]
        public string DsEndereco { get; set; }

        [JsonPropertyName("cd_estado")]
        public string CdEstado { get; set; }

        [JsonPropertyName("gm_lat")]
        public double? GmLat { get; set; }

        [JsonPropertyName("gm_long")]
        public double? GmLong { get; set; }

        [JsonPropertyName("cd_cbo")]
        public string CdCbo { get; set; }

        [JsonPropertyName("cd_cnes")]
        public string CdCnes { get; set; }

        [JsonPropertyName("qt_unidades")]
        public int QtUnidades { get; set; }

        [JsonPropertyName("id_programa")]
        public int IdPrograma { get; set; }

        [JsonPropertyName("ds_programa")]
        public string DsPrograma { get; set; }

        [JsonPropertyName("id_filial")]
        public int IdFilial { get; set; }

        [JsonPropertyName("ds_filial")]
        public string DsFilial { get; set; }

        [JsonPropertyName("ds_tipo")]
        public string ds_tipo { get; set; }
    }
}
