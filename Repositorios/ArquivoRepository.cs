using System.Configuration;
using AtendimentoSemPapel.WebApi.Dtos.RespostaPadrao;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.O4d;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;

namespace AtendimentoSemPapel.WebApi.Repositorios
{

    public class ArquivoRepository : IArquivoRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
        public ArquivoRepository(IConfiguration configuration,
            IO4dGatewayOptionsFactory o4DGatewayOptionsFactory)
        {
            _configuration = configuration;
            _o4dGatewaytFactory = o4DGatewayOptionsFactory;
        }

        public async Task<RespostaPadraoApiDto<dynamic>> ObterImagemPorIdDocumento(string idDocumento)
        {
            //SASBB8GED000501

    
            var retorno = await _o4dGatewaytFactory.ExecutarUnicoResult<RespostaPadraoApiDto<dynamic>>("SASBB8GED000501", new Dictionary<string, object?>()
                             {
                                 { "idDocumento", idDocumento }
                             });

            return retorno;
        }
        //public async Task<RespostaPadraoApiDto<dynamic>> EnviarDoc()
        //{
        //    //SASBB8GED000501

    
        //    //var retorno = await _o4dGatewaytFactory.ExecutarUnicoResult<RespostaPadraoApiDto<dynamic>>("SASBB8GED000501", new Dictionary<string, object?>()
        //    //                 {
        //    //                     { "idDocumento", idDocumento }
        //    //                 });

        //    return retorno;
        //}

    }
}
