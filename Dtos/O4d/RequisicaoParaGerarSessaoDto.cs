namespace AtendimentoSemPapel.WebApi.Dtos.O4d;

public class RequisicaoParaGerarSessaoDto
{
    public string? CodigoServico { get; set; }
    public List<RequisicaoParametroDto>? Parametros { get; set; }
    public string? Token { get; set; }
}
