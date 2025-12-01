using AtendimentoSemPapel.WebApi.Models.Atendimeto;
using AtendimentoSemPapel.WebApi.Models.Lote;

public interface ILoteAtendimentoRepository
{
    Task<IEnumerable<LoteModel>> ListaDeLotesAsync(LoteFilter loteFilter);
    Task<IEnumerable<AtendimentoModel>> ListaDeGuiaLotesAsync(int id);
    Task<IEnumerable<AtendimentoModel>> CriarNovoLoteAsync(int? tipo, int? cd_prestador);
    Task<IEnumerable<dynamic>> AtualizarProtocoloLoteAsync(string numeroprocoloto, int loteId);
    Task<IEnumerable<dynamic>> AtualizarNotaFiscalLoteAsync(int loteId, string numeroDocumento);
    Task<List<string>> BuscarGuiasXmlPorLote(int loteId);

}


