namespace AtendimentoSemPapel.WebApi.Dtos.Requests.Unidade;

public class UnidadeRequest
{
    public string CdPrestador { get; set; }
    public string DsUnidade { get; set; }
    public string AtDivulga { get; set; }
    public string AtImprctr { get; set; }
    public string CdSubtipo { get; set; }
    public string NrAlvara { get; set; }
    public DateTime? DtValidade { get; set; }
    public string CdOperIncl { get; set; }
    public DateTime DhInclusao { get; set; }
    public string CdOperAlt { get; set; }
    public DateTime? DhAlteracao { get; set; }
    public string CdCnes { get; set; }
    public string CdTitulo { get; set; }
    public string CdEmpresa { get; set; }
    public string CdCnpj { get; set; }
    public string TpLogradouro { get; set; }
    public string EnRua { get; set; }
    public string EnBairro { get; set; }
    public string EnCidade { get; set; }
    public string CdEstado { get; set; }
    public string EnNumero { get; set; }
    public string EnComplemento { get; set; }
    public string CdCep { get; set; }
    public string EnPostal { get; set; }
    public string EnZona { get; set; }
    public string EnContato { get; set; }
    public string EnRegiao { get; set; }
    public DateTime? DtNascimento { get; set; }
    public string EnEmail { get; set; }
    public string CdTipo { get; set; }
    public string EnDdd { get; set; }
    public string EnTelefone { get; set; }
    public string NmContato { get; set; }
}
