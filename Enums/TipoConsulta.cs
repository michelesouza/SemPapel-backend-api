using System.Runtime.Serialization;

namespace AtendimentoSemPapel.WebApi.Enums
{
    public enum TipoConsulta
    {
        [EnumMember(Value = "1 - Primeira")]
        Primeira = 1,

        [EnumMember(Value = "2 - Seguimento")]
        Seguimento = 2,

        [EnumMember(Value = "3 - Pré-Natal")]
        PreNatal = 3,

        [EnumMember(Value = "4 - Por encaminhamento")]
        PorEncaminhamento = 4
    }
}
