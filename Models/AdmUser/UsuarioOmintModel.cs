using System.Text.Json.Serialization;

namespace AtendimentoSemPapel.WebApi.Models.AdmUser
{
    public class UsuarioOmintModel
    {
        [JsonPropertyName("LoginUsuario")]
        public string LoginUsuario { get; set; }

        [JsonPropertyName("id_AutenticadorOmint")]
        public int IdAutenticadorOmint { get; set; }

        [JsonPropertyName("id_OperacaoPerfilVinculoOmint")]
        public int IdOperacaoPerfilVinculoOmint { get; set; }

        [JsonPropertyName("id_OperacaoPerfilOmint")]
        public int IdOperacaoPerfilOmint { get; set; }

        [JsonPropertyName("ds_IdentificacaoVinculo")]
        public string DsIdentificacaoVinculo { get; set; }

        [JsonPropertyName("nr_documento_vinculo")]
        public string NrDocumentoVinculo { get; set; }

        [JsonPropertyName("ds_GrupoOmint")]
        public string DsGrupoOmint { get; set; }

        [JsonPropertyName("ds_PerfilOmint")]
        public string DsPerfilOmint { get; set; }

        [JsonPropertyName("id_nivel")]
        public int IdNivel { get; set; }
    }
}
