using System.Runtime.Serialization;

namespace AtendimentoSemPapel.WebApi.Enums
{
    public enum IndicacaoAcidente
    {
        [EnumMember(Value = "0 - Trabalho")]
        Trabalho = 0,

        [EnumMember(Value = "1 - Trânsito")]
        Transito = 1,

        [EnumMember(Value = "2 - Outros Acidentes")]
        Outros = 2,

        [EnumMember(Value = "9 - Não Acidentes")]
        NaoAcidente = 9
    }
}
