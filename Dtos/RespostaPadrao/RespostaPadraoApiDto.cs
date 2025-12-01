namespace AtendimentoSemPapel.WebApi.Dtos.RespostaPadrao;

public class RespostaPadraoApiDto<TResult>
{
    public bool Sucesso { get; set; }

    public List<string> Erros { get; set; }

    public TResult Resultado { get; set; }

    public RespostaPadraoApiDto()
    {

    }

    public RespostaPadraoApiDto(TResult resultado)
    {
        Resultado = resultado;
        Sucesso = true;
    }

    public RespostaPadraoApiDto(List<string> erros)
    {
        Erros = erros;
        Sucesso = false;
    }
}
