using Newtonsoft.Json;

namespace AtendimentoSemPapel.WebApi.Models.Guia;

public class GuiaFilterDto
{
    [JsonProperty(Required = Required.AllowNull)]
    public string guia_id { get; set; }
}