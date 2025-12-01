namespace AtendimentoSemPapel.WebApi.Dtos.O4d;

public class RespostaPadraoDto<T>
{
    public bool Sucesso { get; set; }
    public List<string>? Erros { get; set; }
    public T? Resultado { get; set; }
}
