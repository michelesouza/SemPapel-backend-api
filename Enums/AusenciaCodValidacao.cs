using System.Runtime.Serialization;

namespace AtendimentoSemPapel.WebApi.Enums
{
    public enum AusenciaCodValidacao
    {
        [EnumMember(Value = "01 - Beneficiário internado")]
        BeneficiarioInternado = 1,

        [EnumMember(Value = "02 - Beneficiário em situação de urgência/emergência")]
        BeneficiarioUrgenciaEmergencia = 2,

        [EnumMember(Value = "03 - Intermitência/Instabilidade de sistemas e regularização do atendimento após saída do beneficiário do prestador de serviço")]
        InstabilidadeSistemas = 3,

        [EnumMember(Value = "04 - Beneficiário se negou a transmitir o número do token")]
        NegouTransmitirToken = 4,

        [EnumMember(Value = "05 - Beneficiário em coleta domiciliar")]
        ColetaDomiciliar = 5,

        [EnumMember(Value = "06 - Material para exames enviado ao prestador por terceiros")]
        MaterialEnviadoPorTerceiros = 6,

        [EnumMember(Value = "07 - Beneficiário não possui celular")]
        BeneficiarioSemCelular = 7
    }
}
