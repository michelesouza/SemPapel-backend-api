using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;

namespace AtendimentoSemPapel.WebApi.Repositorios
{
    public class BlobRepo : IBlobRepo
    {
        private readonly IO4dGatewayOptionsFactory _o4d;
        public BlobRepo(IO4dGatewayOptionsFactory o4d) => _o4d = o4d;

        public async Task SalvarNotaFiscalBlobAsync(byte[] conteudo, string idDocumento)
        {
            try
            {
                var parametros = new Dictionary<string, object?>
                {
                    ["idDocumento"] = idDocumento,
                    ["base64"] = conteudo // o byte[] mesmo, o gateway faz o upload
                };

                await _o4d.Executar<object>("SASBB8GED000500", parametros);
            }
            catch (System.Exception)
            {

                throw;
            }
        }
    }
}
