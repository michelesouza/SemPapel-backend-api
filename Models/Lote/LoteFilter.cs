namespace AtendimentoSemPapel.WebApi.Models.Lote;

public class LoteFilter
{
    public string? cd_prestador { get; set; }
    public string? dataInicio { get; set; }
    public string? dataFim { get; set; }
    public string? numeroLote { get; set; }
    public string? protocolo { get; set; }
    public string? TipoGuia { get; set; }
    public bool? isTipo { get; set; }
    public string? lot_id { get; set; }
}
