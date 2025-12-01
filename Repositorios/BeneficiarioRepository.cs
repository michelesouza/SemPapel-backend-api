using AtendimentoSemPapel.Models.Guia;
using AtendimentoSemPapel.WebApi.Dtos.O4d;
using AtendimentoSemPapel.WebApi.Models.Beneficiario;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;
using AtendimentoSemPapel.WebApi.Services.Tiss;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using Newtonsoft.Json;

namespace AtendimentoSemPapel.WebApi.Repositorios
{
    public class BeneficiarioRepository : IBeneficiarioRepository
    {
        #region Propriedades
        private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
        private readonly VariaveisAmbiente _variaveisAmbiente;
        #endregion

        public BeneficiarioRepository(VariaveisAmbiente variaveisAmbiente, IO4dGatewayOptionsFactory o4DGatewayOptionsFactory)
        {
            _o4dGatewaytFactory = o4DGatewayOptionsFactory;
            _variaveisAmbiente = variaveisAmbiente;
        }


        public async Task<IEnumerable<BeneficiarioModel>> GetBeneficiario(BeneficiarioFilter beneficiarioFilter)
        {

            var filtro = beneficiarioFilter;
            var model = new O4DParamDto<BeneficiarioFilter> { filters = new List<BeneficiarioFilter> { filtro } };
            var json = JsonConvert.SerializeObject(model);
            var obj = await _o4dGatewaytFactory.Executar<BeneficiarioModel>("SASSA000683",
                new Dictionary<string, object> { { "cdtitulo", beneficiarioFilter.cdtitulo} ,
                    {"idfilial",  beneficiarioFilter.idfilial },
                    {"nome", beneficiarioFilter.nome }
                }
            );
            return obj;
        }

        public async Task<IEnumerable<dynamic>> GetElegibilidade(Elegibilidade elegibilidade)
        {
            var resultado = await _o4dGatewaytFactory.Executar<dynamic>(
                "SASSA0001",
                new Dictionary<string, object> {
                    { "ve_cd_prestador", elegibilidade.ve_cd_prestador},
                    { "ve_data", elegibilidade.ve_data}, 
                    { "ve_ds_beneficiario", elegibilidade.ve_ds_beneficiario},
                    {"ve_nr_credencial", elegibilidade.ve_nr_credencial}, }
            );


            return resultado;
        }
          public async Task<IEnumerable<dynamic>> GetElegibilidadeDetalhe(ElegibilidadePlus elegibilidade)
        {
            var resultado = await _o4dGatewaytFactory.Executar<dynamic>(
                "SASSA0006",
                new Dictionary<string, object> {
                    { "ve_cd_prestador", elegibilidade.ve_cd_prestador},
                    { "ve_data", elegibilidade.ve_data}, 
                    { "ve_ds_beneficiario", elegibilidade.ve_ds_beneficiario},
                    {"ve_nr_credencial", elegibilidade.ve_nr_credencial}, 
                    {"ve_nr_documento", elegibilidade.ve_nr_documento}, 
                    {"ve_tp_documento", elegibilidade.ve_tp_documento}, }
            );


            return resultado;
        }

    }

}
