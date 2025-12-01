using AtendimentoSemPapel.WebApi.Dtos.Responses.TesteResponseEncurtadorLink;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;

namespace AtendimentoSemPapel.WebApi.Repositorios;

[Obsolete("Exemplo de repositório. Apagar quando não for mais necessário.")]
public class TesteRepo : ITesteRepo
{
    #region Propriedades

    private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
    private readonly VariaveisAmbiente _variaveisAmbiente;

    #endregion


    #region Construtores

    public TesteRepo(
        IO4dGatewayOptionsFactory o4DGatewayOptionsFactory,
        VariaveisAmbiente variaveisAmbiente
    )
    {
        _o4dGatewaytFactory = o4DGatewayOptionsFactory;
        _variaveisAmbiente = variaveisAmbiente;
    }

    #endregion


    #region Métodos públicos

    public Task<object> Criar(object novo)
    {
        throw new NotImplementedException();
    }

    public Task<object> Atualizar(object atualizado)
    {
        throw new NotImplementedException();
    }

    public Task<object> ObterPorId(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<object>> ObterTodos()
    {
        throw new NotImplementedException();
    }

    public Task<bool> Remover(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<object>> Listar(object dtoComFiltro)
    {
        throw new NotImplementedException();
    }

    public async Task<TesteResponseEncurtadorLinkResponseDto?> ExemploChamadaO4d_EncurtadorLink(string urlParaEncurtar)
    {
        var o4dCodServico = _variaveisAmbiente.ObterValorPelaKey("O4D_COD_SERVICO_ENCURTA_LINK_TESTE")!;

        var retorno = await _o4dGatewaytFactory.Executar<TesteResponseEncurtadorLinkResponseDto>(o4dCodServico, new Dictionary<string, object?>()
        {
            { "original", urlParaEncurtar }
            // demais parâmetros, pode até receber um DTO de filtro e passar as propriedades dele aqui
        });

        return retorno?.FirstOrDefault();
    }

    //Apagar, é apenas exemplo para chamadas de serviços rest que não devolvem enumerable
    public async Task<string?> ExemploChamadaO4d_EncurtadorLink_UnicoResult(string urlParaEncurtar)
    {
        var o4dCodServico = _variaveisAmbiente.ObterValorPelaKey("O4D_COD_SERVICO_ENCURTA_LINK_TESTE")!;

        var retorno = await _o4dGatewaytFactory.ExecutarUnicoResult<string>(o4dCodServico, new Dictionary<string, object>()
        {
            { "original", urlParaEncurtar }
            // demais parâmetros, pode até receber um DTO de filtro e passar as propriedades dele aqui
        });

        return retorno;
    }

    #endregion
}
