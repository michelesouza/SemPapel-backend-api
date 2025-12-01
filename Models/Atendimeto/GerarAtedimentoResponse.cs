using System.Text.Json.Serialization;
using AtendimentoSemPapel.WebApi.Models.Beneficiario;
using AtendimentoSemPapel.WebApi.Models.Medicos;
using AtendimentoSemPapel.WebApi.Models.Procedimento;

namespace AtendimentoSemPapel.WebApi.Models.Atendimeto
{
    public class GerarAtedimentoResponse
    {
        [JsonPropertyName("beneficiario")]
        public CBeneficiarioDto Beneficiario { get; set; }

        [JsonPropertyName("medico")]
        public RpMedicoDto Medico { get; set; }

        [JsonPropertyName("procedimento")]
        public List<RpProcedimentoDto> Procedimento { get; set; } = new();

        [JsonPropertyName("token")]
        public string Token { get; set; }

        [JsonPropertyName("guiaId")]
        public int GuiaId { get; set; }

        [JsonPropertyName("xml")]
        public string Xml { get; set; }
    }

    public class CBeneficiarioDto
    {
        [JsonPropertyName("cd_titulo")]
        public string CdTitulo { get; set; }

        // No seu JSON vem número (71133), então aqui é int
        [JsonPropertyName("sq_beneficiario")]
        public int SqBeneficiario { get; set; }

        [JsonPropertyName("ds_pessoa")]
        public string DsPessoa { get; set; }

        [JsonPropertyName("linha")]
        public string Linha { get; set; }

        [JsonPropertyName("vigencia")]
        public DateTime? Vigencia { get; set; }

        [JsonPropertyName("cpf")]
        public string Cpf { get; set; }

        [JsonPropertyName("dt_nascimento")]
        public DateTime? DtNascimento { get; set; }

        [JsonPropertyName("idade")]
        public short Idade { get; set; }

        [JsonPropertyName("sexo")]
        public string Sexo { get; set; }

        // Mantidos como string para aceitar ""
        [JsonPropertyName("cd_produto")]
        public string CdProduto { get; set; }

        [JsonPropertyName("cd_linha")]
        public string CdLinha { get; set; }

        [JsonPropertyName("cd_plano")]
        public string CdPlano { get; set; }

        [JsonPropertyName("id_plano")]
        public int IdPlano { get; set; }

        [JsonPropertyName("id_beneplano")]
        public int IdBeneplano { get; set; }

        [JsonPropertyName("sq_credencial")]
        public string SqCredencial { get; set; }

        [JsonPropertyName("at_dac")]
        public string AtDac { get; set; }

        [JsonPropertyName("fimplano")]
        public DateTime? FimPlano { get; set; }

        [JsonPropertyName("tipo")]
        public string Tipo { get; set; }
    }

    public class RpMedicoDto
    {
        [JsonPropertyName("staff")]
        public bool Staff { get; set; }

        [JsonPropertyName("cpf")]
        public string Cpf { get; set; }

        [JsonPropertyName("uf")]
        public string Uf { get; set; }

        [JsonPropertyName("crm")]
        public string Crm { get; set; }

        [JsonPropertyName("nome")]
        public string Nome { get; set; }

        [JsonPropertyName("flagAtende")]
        public bool FlagAtende { get; set; }

        // String para aceitar "S"/"N" (ou vazio, se ocorrer)
        [JsonPropertyName("atendeTelemed")]
        public string AtendeTelemed { get; set; }
    }

    public class RpProcedimentoDto
    {
        [JsonPropertyName("cd_externo")]
        public string CdExterno { get; set; }

        [JsonPropertyName("ds_externo")]
        public string DsExterno { get; set; }

        [JsonPropertyName("data")]
        public DateTime? Data { get; set; }

        [JsonPropertyName("qt_autorizado")]
        public int? QtAutorizado { get; set; }

        [JsonPropertyName("qt_solicitado")]
        public int? QtSolicitado { get; set; }

        [JsonPropertyName("valor")]
        public string Valor { get; set; }
    }
}