using AtendimentoSemPapel.WebApi.Dtos.O4d;

namespace AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;

public interface IGatewayO4D
{
    Task<SessaoLoginDto?> GerarSessao(List<RequisicaoParametroDto>? parametrosAdicionais = null, bool usarSomenteEssesParametros = false);

    Task<U?> ExecutarServico<U>(RequisicaoComServicoBaseDto requestDTO);

    Task<U?> ExecutarServicoUnicoResult<U>(RequisicaoComServicoBaseDto requestDTO);
}
