using System.Runtime.Serialization;

namespace AtendimentoSemPapel.WebApi.Enums
{
    public enum CaraterAtendimento
    {
        [EnumMember(Value = "1 - Eletiva")]
        Eletiva = 1,

        [EnumMember(Value = "2 - Urgência/Emergência")]
        UrgenciaEmergencia = 2
    }
}
