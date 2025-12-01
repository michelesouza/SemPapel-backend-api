using System.Text.Json.Serialization;

namespace AtendimentoSemPapel.WebApi.Models.AdmUser
{
    public class UsuarioOperacaoPerfilOmintModel
    {
        [JsonPropertyName("id_usuario")]
        public int IdUsuario { get; set; }

        [JsonPropertyName("ds_usuario")]
        public string DsUsuario { get; set; }

        [JsonPropertyName("tp_documento")]
        public string TpDocumento { get; set; }

        [JsonPropertyName("nr_documento")]
        public string NrDocumento { get; set; }

        [JsonPropertyName("dt_nascimento")]
        public DateTime? DtNascimento { get; set; }

        [JsonPropertyName("dh_AlteracaoData")]
        public DateTime? DhAlteracaoData { get; set; }

        [JsonPropertyName("id_Status")]
        public int? IdStatus { get; set; }

        [JsonPropertyName("id_AutenticadorOmint")]
        public int? IdAutenticadorOmint { get; set; }

        [JsonPropertyName("LoginUsuario")]
        public string LoginUsuario { get; set; }

        [JsonPropertyName("SenhaUsuario")]
        public string SenhaUsuario { get; set; }

        [JsonPropertyName("id_AutenticadorRedeSocial")]
        public int? IdAutenticadorRedeSocial { get; set; }

        [JsonPropertyName("id_UsuarioRedeSocial")]
        public string IdUsuarioRedeSocial { get; set; }

        [JsonPropertyName("id_IdentificacaoRedeSocial")]
        public string IdIdentificacaoRedeSocial { get; set; }

        [JsonPropertyName("ds_IdentificacaoRedeSocial")]
        public string DsIdentificacaoRedeSocial { get; set; }

        [JsonPropertyName("id_ContaDispositivoOmint")]
        public string IdContaDispositivoOmint { get; set; }

        [JsonPropertyName("id_OperacaoPerfilVinculoOmint")]
        public int? IdOperacaoPerfilVinculoOmint { get; set; }

        [JsonPropertyName("id_UsuarioOperacaoPerfilVinculoOmint")]
        public int? IdUsuarioOperacaoPerfilVinculoOmint { get; set; }

        [JsonPropertyName("id_Status_UsuarioOperacaoPerfilVinculoOmint")]
        public int? IdStatusUsuarioOperacaoPerfilVinculoOmint { get; set; }

        [JsonPropertyName("id_OperacaoPerfilOmint")]
        public int? IdOperacaoPerfilOmint { get; set; }

        [JsonPropertyName("nr_IdentificacaoVinculo")]
        public string NrIdentificacaoVinculo { get; set; }

        [JsonPropertyName("ds_IdentificacaoVinculo")]
        public string DsIdentificacaoVinculo { get; set; }

        [JsonPropertyName("tp_ControleExibicao")]
        public string TpControleExibicao { get; set; }

        [JsonPropertyName("nr_documento_vinculo")]
        public string NrDocumentoVinculo { get; set; }

        [JsonPropertyName("id_GrupoOmint")]
        public int? IdGrupoOmint { get; set; }

        [JsonPropertyName("ds_GrupoOmint")]
        public string DsGrupoOmint { get; set; }

        [JsonPropertyName("id_OperacaoOmint")]
        public int? IdOperacaoOmint { get; set; }

        [JsonPropertyName("ds_OperacaoOmint")]
        public string DsOperacaoOmint { get; set; }

        [JsonPropertyName("id_PerfilOmint")]
        public int? IdPerfilOmint { get; set; }

        [JsonPropertyName("ds_PerfilOmint")]
        public string DsPerfilOmint { get; set; }

        [JsonPropertyName("id_nivel")]
        public int? IdNivel { get; set; }
    }
}
