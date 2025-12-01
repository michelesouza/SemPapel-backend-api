namespace AtendimentoSemPapel.WebApi.Dtos.O4d;

public class RequisicaoComServicoBaseDto
{
    public string? CodigoServico { get; set; }
    public string? SessaoId { get; set; }
    public List<RequisicaoParametroDto>? Parametros { get; set; }
}
