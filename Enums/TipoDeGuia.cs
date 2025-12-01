using System.Runtime.Serialization;

namespace AtendimentoSemPapel.WebApi.Enums
{   
    public enum TipoDeGuia
    {
        [EnumMember(Value = "1 - Consulta")]
        CONSULTA = 1,

        [EnumMember(Value = "2 - SPADT")]
        SPADT = 2,

        [EnumMember(Value = "3 - Honorário")]
        HONORARIO = 3,

        [EnumMember(Value = "4 - Odonto")]
        ODONTO = 4
    }
}
