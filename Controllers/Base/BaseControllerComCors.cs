using Microsoft.AspNetCore.Cors;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using AtendimentoSemPapel.WebApi.Utils.Http.Interfaces;

namespace AtendimentoSemPapel.WebApi.Controllers.Base;

/// <summary>
/// Controllers que herdam desta classe terão o CORS habilitado.
/// </summary>
[EnableCors(Cors_Constantes.NOME_CORS_POLICY)]
public class BaseControllerComCors : BaseControllers
{
    #region Constructor

    public BaseControllerComCors(IRequisicaoAtual requisicaoAtual) : base(requisicaoAtual)
    {
    }

    #endregion
}
