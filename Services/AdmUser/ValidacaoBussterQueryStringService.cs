using AtendimentoSemPapel.WebApi.Dtos;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.AdmUser.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using AtendimentoSemPapel.WebApi.Utils.DefaultLogger.Interfaces;

namespace AtendimentoSemPapel.WebApi.Services.AdmUser
{
    public class ValidacaoBussterQueryStringService : IValidacaoBussterQueryStringService
    {
        #region Propriedades

        private readonly IAdmUserWebRepo _admUserWebRepo;
        private readonly IDefaultAppLogger _logger;
        private readonly VariaveisAmbiente _variaveisAmbiente;

        #endregion

        #region Construtor

        public ValidacaoBussterQueryStringService(
            IAdmUserWebRepo admUserWebRepo,
            IDefaultAppLogger logger,
            VariaveisAmbiente variaveisAmbiente
        )
        {
            _admUserWebRepo = admUserWebRepo;
            _logger = logger;
            _variaveisAmbiente = variaveisAmbiente;
        }

        #endregion

        #region Métodos Públicos

        public async Task<DadosUsuarioDto?> ExtrairUsuarioPelaQueryStringBusster(string urlETodaQueryString)
        {
            var dadosLoginPelaQueryString = await _admUserWebRepo.ObterDadosUsuarioPorQueryStringBusster(urlETodaQueryString);
            if (dadosLoginPelaQueryString is null)
                return null;

            if (dadosLoginPelaQueryString.at_validacao != true)
            {
                _logger.Error(new Exception(), $"Busster URL inválida: {urlETodaQueryString}, " +
                    $"retorno {nameof(dadosLoginPelaQueryString.at_validacao)} = false" +
                    $" e {nameof(dadosLoginPelaQueryString.ds_validacao)} = {dadosLoginPelaQueryString.ds_validacao}");

                return null;
            }

            // não podemos prosseguir sem o id_usuario e login
            if (dadosLoginPelaQueryString.id_usuario is null || string.IsNullOrEmpty(dadosLoginPelaQueryString.ds_LoginUsuario))
            {
                _logger.Error(new Exception(), $"Busster URL inválida: {urlETodaQueryString}, dados de usuário id e login são obrigatórios. " +
                    $"retorno {nameof(dadosLoginPelaQueryString.id_usuario)} = {dadosLoginPelaQueryString.id_usuario}" +
                    $" e {nameof(dadosLoginPelaQueryString.ds_LoginUsuario)} = {dadosLoginPelaQueryString.ds_LoginUsuario}");

                return null;
            }

            var dados = new DadosUsuarioDto(
                id: dadosLoginPelaQueryString.id_usuario,
                login: dadosLoginPelaQueryString.ds_LoginUsuario,
                nome: dadosLoginPelaQueryString.ds_LoginUsuario,
                email: dadosLoginPelaQueryString.ds_LoginUsuario,
                permissoes: null,
                grupos: null,
                urlBusster: urlETodaQueryString
            );


            return dados;
        }

        #endregion
    }
}
