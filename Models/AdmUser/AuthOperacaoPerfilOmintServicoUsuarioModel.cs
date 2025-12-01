namespace AtendimentoSemPapel.WebApi.Models.AdmUser
{
    /// <summary>
    /// Quando a autenticação é por querystring criptografada, é preciso executar um serviço no O4D para obter os dados do usuário. <br/>
    /// Essa modal representa o retorno desse serviço.
    /// </summary>
    public class AuthOperacaoPerfilOmintServicoUsuarioModel
    {
        public int? id_usuario { get; set; }
        public string? nr_IdentificacaoVinculo { get; set; }
        public string? ds_LoginUsuario { get; set; }
        public string? ds_ServicoURL { get; set; }
        public int? id_ContaPerfilLegado { get; set; }
        public int? id_OperacaoPerfilVinculoOmint { get; set; }

        /// <summary>
        /// Se é um login via querystring válido ou não.
        /// </summary>
        public bool? at_validacao { get; set; }

        /// <summary>
        /// Descrição do resultado da validação.
        /// </summary>
        public string? ds_validacao { get; set; }
    }
}
