using AtendimentoSemPapel.WebApi.Dtos;
using AtendimentoSemPapel.WebApi.Utils.Http.Interfaces;

namespace AtendimentoSemPapel.WebApi.Utils.Http;

public class RequisicaoAtual : IRequisicaoAtual
{
    #region Propriedades

    readonly List<string> _erros = new();
    private DadosUsuarioDto? _usuarioLogado;
    readonly Guid Id = Guid.NewGuid();
    private string? _hashDownload;
    private string? _sessaoO4D;

    #endregion


    #region Construtores

    public RequisicaoAtual()
    {
    }

    #endregion


    #region Métodos públicos

    public List<string> GetErros()
    {
        return _erros;
    }

    public void SetErro(string mensagemErro)
    {
        _erros.Add(mensagemErro);
    }

    public void SetUsuarioLogado(DadosUsuarioDto usuario)
    {
        _usuarioLogado = usuario;
    }

    public DadosUsuarioDto? GetUsuarioLogado()
    {
        return _usuarioLogado;
    }

    public bool TemErros()
    {
        return _erros.Any();
    }

    public void LimparErros()
    {
        _erros.Clear();
    }

    public void SetHashDownload(string hashDownload)
    {
        _hashDownload = hashDownload;
    }

    public string? GetHashDownload()
    {
        return _hashDownload;
    }

    public void SetSessaoO4D(string sessaoO4D)
    {
        _sessaoO4D = sessaoO4D;
    }

    public string? GetSessaoO4D()
    {
        return _sessaoO4D;
    }

    #endregion
}
