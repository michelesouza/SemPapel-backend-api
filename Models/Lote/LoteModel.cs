using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace AtendimentoSemPapel.WebApi.Models.Lote;

public class LoteModel
{
    [JsonPropertyName("ID")]
    public int? Id { get; set; }

    [JsonPropertyName("CD_PRESTADOR")]
    public int? CdPrestador { get; set; }

    [JsonPropertyName("LOT_STATUS")]
    public int? LotStatus { get; set; }

    [JsonPropertyName("LOT_NUMBER")]
    public int? LotNumber { get; set; }

    [JsonPropertyName("GUIDE_TYPE")]
    public int? GuideType { get; set; }

    [JsonPropertyName("LOT_GUIDE_COUNT")]
    public int? LotGuideCount { get; set; }

    [JsonPropertyName("LOT_DELETE")]
    public bool? LotDelete { get; set; }

    [JsonPropertyName("CREATED")]
    public DateTime? Created { get; set; }

    [JsonPropertyName("UPDATED")]
    public DateTime? Updated { get; set; }

    [JsonPropertyName("DOCUMENT_ID")]
    public string DocumentId { get; set; } = string.Empty;

    [JsonPropertyName("LOT_PRICE")]
    public decimal? LotPrice { get; set; }

    // Mantido como string porque vem "1" (texto) no seu exemplo
    [JsonPropertyName("LOT_SEQUENCE_NUMBER")]
    public string LotSequenceNumber { get; set; } = string.Empty;

    // Pode vir nulo no banco
    [JsonPropertyName("LOT_PROTOCOL_NUMBER")]
    public string? LotProtocolNumber { get; set; }

    [JsonPropertyName("LOT_RETRIEVE")]
    public bool? LotRetrieve { get; set; }

    [JsonPropertyName("LOT_VERSION_TISS")]
    public string LotVersionTiss { get; set; } = string.Empty;
}