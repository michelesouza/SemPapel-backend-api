using System.Text.Json.Serialization;

namespace AtendimentoSemPapel.WebApi.Dtos.Requests.Atendimento;

public class GerarAtedimentoRequest
{
    [JsonPropertyName("cd_prestador")]
    public string cd_prestador { get; set; }

    [JsonPropertyName("beneficiario")]
    public BeneficiarioDto Beneficiario { get; set; }

    [JsonPropertyName("medico")]
    public MedicoDto Medico { get; set; }

    [JsonPropertyName("procedimento")]
    public List<ProcedimentoDto> Procedimento { get; set; } = new();

    [JsonPropertyName("token")]
    public string Token { get; set; }

    [JsonPropertyName("guiaId")]
    public int GuiaId { get; set; }

    [JsonPropertyName("xml")]
    public string Xml { get; set; }
}

public class BeneficiarioDto
{
    [JsonPropertyName("cd_titulo")]
    public string CdTitulo { get; set; }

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

public class MedicoDto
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


    [JsonPropertyName("atendeTelemed")]
    public string AtendeTelemed { get; set; }
}

public class ProcedimentoDto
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

    [JsonPropertyName("CodDente")]
    public string CodDente { get; set; }

    [JsonPropertyName("CodRegiao")]
    public string CodRegiao { get; set; }

    [JsonPropertyName("DenteFace")]

    public string DenteFace { get; set; }
}
