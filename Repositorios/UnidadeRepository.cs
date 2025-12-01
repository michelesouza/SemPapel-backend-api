using AtendimentoSemPapel.WebApi.Dtos.Requests.Unidade;
using AtendimentoSemPapel.WebApi.Models;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;

namespace AtendimentoSemPapel.WebApi.Repositorios
{
    public class UnidadeRepository : IUnidadeRepository
    {
        private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
        private readonly VariaveisAmbiente _variaveisAmbiente;

        public UnidadeRepository(
            IO4dGatewayOptionsFactory o4DGatewayOptionsFactory,
            VariaveisAmbiente variaveisAmbiente
        )
        {
            _o4dGatewaytFactory = o4DGatewayOptionsFactory;
            _variaveisAmbiente = variaveisAmbiente;
        }

        public async Task<IEnumerable<UnidadeModel>> GetByPrestadorAsync(int cd_prestador, int? sr_unidade)
        {
            return await _o4dGatewaytFactory.Executar<UnidadeModel>("SASSA000583",
                new Dictionary<string, object>
                {
                    { "cd_prestador", cd_prestador },
                    { "sr_unidade", sr_unidade }
                }
            );
        }

        public async Task<IEnumerable<UnidadeModel>> InserirAsync(UnidadeRequest request)
        {
            var parametros = new Dictionary<string, object>
                            {
                                { "cd_prestador", request.CdPrestador },
                                { "ds_unidade", request.DsUnidade },
                                { "at_divulga", request.AtDivulga },
                                { "at_imprctr", request.AtImprctr },
                                { "cd_subtipo", request.CdSubtipo },
                                { "nr_alvara", request.NrAlvara },
                                { "dt_validade", request.DtValidade },
                                { "cd_oper_incl", request.CdOperIncl },
                                { "dh_inclusao", request.DhInclusao },
                                { "cd_oper_alt", request.CdOperAlt },
                                { "dh_alteracao", request.DhAlteracao },
                                { "cd_cnes", request.CdCnes },
                                { "id_filial", 1 },
                                { "cd_cnes_isValid", null },
                                { "dh_validacao_cnes", null },
                                { "response_cnes_api", null },
                                { "cd_titulo", request.CdTitulo },
                                { "cd_empresa", request.CdEmpresa },
                                { "cd_cnpj", request.CdCnpj },
                                { "tp_logradouro", request.TpLogradouro },
                                { "en_rua", request.EnRua },
                                { "en_bairro", request.EnBairro },
                                { "en_cidade", request.EnCidade },
                                { "cd_estado", request.CdEstado },
                                { "en_numero", request.EnNumero },
                                { "en_complemento", request.EnComplemento },
                                { "cd_cep", request.CdCep },
                                { "en_postal", request.EnPostal },
                                { "en_zona", request.EnZona },
                                { "en_contato", request.EnContato },
                                { "en_regiao", request.EnRegiao },
                                { "dt_nascimento", request.DtNascimento },
                                { "en_email", request.EnEmail },
                                { "cd_tipo", request.CdTipo },
                                { "en_ddd", request.EnDdd },
                                { "en_telefone", request.EnTelefone },
                                { "nm_contato", request.NmContato }
                            };

            var resultado = await _o4dGatewaytFactory.Executar<UnidadeModel>("SASCPRE000582", parametros);
            return resultado;
        }

        public async Task<dynamic> DeletarAsync(int unidade)
        {
            var parametros = new Dictionary<string, object>
            {
                { "sr_endereco", unidade }
            };

            await _o4dGatewaytFactory.Executar<dynamic>(
                "SASCPRE000588",
                parametros
            );

            return new 
            {
                Sucesso = true,
                Mensagem = "Unidade excluída com sucesso."
            };
        }
    }
}
