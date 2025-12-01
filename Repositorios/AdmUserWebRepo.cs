using AtendimentoSemPapel.WebApi.Contracts;
using AtendimentoSemPapel.WebApi.Models.AdmUser;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using AtendimentoSemPapel.WebApi.Utils.DefaultLogger.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Http.Interfaces;
using UsuarioLogadoLoginRequest = AtendimentoSemPapel.WebApi.Contracts.UsuarioLogadoLoginRequest;

namespace AtendimentoSemPapel.WebApi.Repositorios
{
    public class AdmUserWebRepo : IAdmUserWebRepo
    {
        #region Propriedades

        private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
        private readonly VariaveisAmbiente _variaveisAmbiente;
        private readonly IRequisicaoAtual _requisicaoAtual;
        private readonly IDefaultAppLogger _logger;

        #endregion


        #region Construtor

        public AdmUserWebRepo(
            IO4dGatewayOptionsFactory o4DGatewayOptionsFactory,
            VariaveisAmbiente variaveisAmbiente,
            IRequisicaoAtual requisicaoAtual,
            IDefaultAppLogger logger
        )
        {
            _o4dGatewaytFactory = o4DGatewayOptionsFactory;
            _variaveisAmbiente = variaveisAmbiente;
            _requisicaoAtual = requisicaoAtual;
            _logger = logger;
        }

        #endregion


        #region Métodos públicos

        public async Task<AuthOperacaoPerfilOmintServicoUsuarioModel?> ObterDadosUsuarioPorQueryStringBusster(string urlETodaQueryString)
        {
            if (string.IsNullOrEmpty(urlETodaQueryString))
                return null;

            // #cd1#= na url é equivalente a id_OperacaoPerfilVinculoOmint
            // #cd2#= na url é equivalente a id_OperacaoPerfilOmintServico
            // #cd4#= na url é equivalente a id_AutenticadorOmint
            var strId_OperacaoPerfilVinculoOmint = RetornarValorDaQueryStringBusster(urlETodaQueryString, "cd1=");
            if (string.IsNullOrEmpty(strId_OperacaoPerfilVinculoOmint))
            {
                _requisicaoAtual.SetErro(CodigosErros.DADOS_INVALIDOS_PARA_AUTENTICACAO);
                _logger.Error(new Exception(), $"Busster URL inválida: {urlETodaQueryString}, não foi possível recuperar o id_OperacaoPerfilVinculoOmint da key #cd1#");
                return null;
            }

            var strId_OperacaoPerfilOmintServico = RetornarValorDaQueryStringBusster(urlETodaQueryString, "cd2=");
            if (string.IsNullOrEmpty(strId_OperacaoPerfilOmintServico))
            {
                _requisicaoAtual.SetErro(CodigosErros.DADOS_INVALIDOS_PARA_AUTENTICACAO);
                _logger.Error(new Exception(), $"Busster URL inválida: {urlETodaQueryString}, não foi possível recuperar o id_OperacaoPerfilOmintServico da key #cd2#");
                return null;
            }

            var strId_AutenticadorOmint = RetornarValorDaQueryStringBusster(urlETodaQueryString, "cd4=");
            if (string.IsNullOrEmpty(strId_AutenticadorOmint))
            {
                _requisicaoAtual.SetErro(CodigosErros.DADOS_INVALIDOS_PARA_AUTENTICACAO);
                _logger.Error(new Exception(), $"Busster URL inválida: {urlETodaQueryString}, não foi possível recuperar o id_AutenticadorOmint da key #cd4#");
                return null;
            }


            var resultado = await _o4dGatewaytFactory.Executar<AuthOperacaoPerfilOmintServicoUsuarioModel>("SASADMUSER000502", new Dictionary<string, object?>()
            {
                { "id_OperacaoPerfilOmintServico", int.Parse(strId_OperacaoPerfilOmintServico) },
                { "id_OperacaoPerfilVinculoOmint", int.Parse(strId_OperacaoPerfilVinculoOmint) },
                { "id_AutenticadorOmint", int.Parse(strId_AutenticadorOmint) },
                { "ds_UrlServico", urlETodaQueryString }
            });

            return resultado?.FirstOrDefault();
        }

        #endregion

        #region Métodos privados

        public string RetornarValorDaQueryStringBusster(string urlBusster, string parteDaUrlEquivalente)
        {

            // se string não contem a parte, retorna vazio
            if (!urlBusster.Contains(parteDaUrlEquivalente))
                return "";

            var tmpStrValor = urlBusster.Split(new string[] { parteDaUrlEquivalente }, StringSplitOptions.None)[1];
            return tmpStrValor.Split(new string[] { "&" }, StringSplitOptions.None)[0]?.Trim() ?? "";
        }
        #endregion

        public async Task<UsuarioOperacaoPerfilOmintModel?> ObterDadosUsuario(UsuarioLogadoLoginRequest usuario)
        {
            if (usuario == null)
                return null;

            var resultado = await _o4dGatewaytFactory.Executar<UsuarioOperacaoPerfilOmintModel>("SASSA000723", new Dictionary<string, object?>()
            {
                { "LoginUsuario", usuario.Login },
                { "SenhaUsuario", usuario.Senha }

            });
            return resultado?.FirstOrDefault();
        }

        public async Task<UsuarioOmintModel?> ObterDadosUsuarioRotina(UsuarioLogadoLoginRequest usuario)
        {
            if (usuario == null)
                return null;

            var resultado = await _o4dGatewaytFactory.Executar<UsuarioOmintModel>("SASADMUSER000534", new Dictionary<string, object?>()
            {
                { "Login", usuario.Login },
                { "Senha", usuario.Senha }

            });
            return resultado?.FirstOrDefault();
        }

        public async Task<UrlBussterModel?> ObterUrlBussterQuey(int idPerfil, int idPerfilVinculo, string identificacao)
        {
            var resultado = await _o4dGatewaytFactory.Executar<UrlBussterModel?>("SASGA2032", new Dictionary<string, object?>()
            {
                { "at_GravaChamado", "N"},
                { "id_OperacaoPerfilOmintServico", 678 },
                { "id_OperacaoPerfilVinculoOmint", idPerfilVinculo },
                { "nr_IdentificacaoVinculo", identificacao }

            });
            return resultado?.FirstOrDefault();
        }

    }
}
