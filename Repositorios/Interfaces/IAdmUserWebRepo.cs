using AtendimentoSemPapel.WebApi.Contracts;
using AtendimentoSemPapel.WebApi.Models.AdmUser;

namespace AtendimentoSemPapel.WebApi.Repositorios.Interfaces
{
    /// <summary>
    /// Acessar camada de dados sob domínio do AdmUserWeb (geralmente chamando serviços O4D)
    /// </summary>
    public interface IAdmUserWebRepo
    {
        /// <summary>
        /// Recuperar os dados do usuário do AdmUserWeb validando a QueryString do Busster <br/>
        /// Se retornar null, a QueryString não é válida
        /// </summary>
        /// <param name="urlETodaQueryString">URL completa com o buster, não somente a parte com a querystring</param>
        /// <returns></returns>
        Task<AuthOperacaoPerfilOmintServicoUsuarioModel?> ObterDadosUsuarioPorQueryStringBusster(
            string urlETodaQueryString
        );



        Task<UsuarioOperacaoPerfilOmintModel?> ObterDadosUsuario(UsuarioLogadoLoginRequest usuario);
        Task<UrlBussterModel?> ObterUrlBussterQuey(int idPerfil, int idPerfilVinculo, string identificacao);
        Task<UsuarioOmintModel?> ObterDadosUsuarioRotina(UsuarioLogadoLoginRequest usuario);
    }
}
