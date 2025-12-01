using System.Runtime.Serialization;

namespace AtendimentoSemPapel.WebApi.Enums
{
    public enum RegimeAtendimento
    {
        [EnumMember(Value = "01 - Ambulatorial")]
        Ambulatorial = 1,

        [EnumMember(Value = "02 - Domiciliar")]
        Domiciliar = 2,

        [EnumMember(Value = "03 - Internação")]
        Internacao = 3,

        [EnumMember(Value = "04 - Pronto Socorro")]
        ProntoSocorro = 4,

        [EnumMember(Value = "05 - Telessaúde")]
        Telessaude = 5
    }
}
