using Newtonsoft.Json;

namespace AtendimentoSemPapel.WebApi.Dtos.O4d
{

    [JsonObject()]
    public class O4DParamDto<T>
    {
        public List<T> filters { get; set; }

        public O4DParamDto()
        {
            filters = new List<T>();
        }
    }
}
