using Newtonsoft.Json;

namespace AtendimentoSemPapel.WebApi.Models.Lote;

public class CriarLoteRequest
{
    [JsonProperty("cd_prestador")]
    public string cd_prestador { get; set; } = string.Empty;

    [JsonProperty("lot_status")]
    public int lot_status { get; set; }

    [JsonProperty("guide_type")]
    public int guide_type { get; set; }

    [JsonProperty("lot_guide_count")]
    public int lot_guide_count { get; set; }

    [JsonProperty("document_id")]
    public string document_id { get; set; } = string.Empty;

    [JsonProperty("lot_price")]
    public decimal lot_price { get; set; }

    [JsonProperty("lot_sequence_number")]
    public string lot_sequence_number { get; set; } = string.Empty;

    [JsonProperty("lot_protocol_number")]
    public string lot_protocol_number { get; set; } = string.Empty;

    [JsonProperty("lot_retrieve")]
    public int lot_retrieve { get; set; }

    [JsonProperty("lot_version_tiss")]
    public string lot_version_tiss { get; set; } = string.Empty;
}
