using System.Runtime.Serialization;

namespace AtendimentoSemPapel.WebApi.Enums
{
    public enum ConselhoProfissional
    {
        [EnumMember(Value = "01 - CRESS (Conselho Regional de Serviço Social)")]
        Cress = 1,

        [EnumMember(Value = "02 - COREN (Conselho Regional de Enfermagem)")]
        Coren = 2,

        [EnumMember(Value = "03 - CRF (Conselho Regional de Farmácia)")]
        Crf = 3,

        [EnumMember(Value = "04 - CRFA (Conselho Regional de Fonoaudiologia)")]
        Crfa = 4,

        [EnumMember(Value = "05 - CREFITO (Conselho Regional de Fisioterapia e Terapia Ocupacional)")]
        Crefito = 5,

        [EnumMember(Value = "06 - CRM (Conselho Regional de Medicina)")]
        Crm = 6,

        [EnumMember(Value = "07 - CRN (Conselho Regional de Nutrição)")]
        Crn = 7,

        [EnumMember(Value = "08 - CRO (Conselho Regional de Odontologia)")]
        Cro = 8,

        [EnumMember(Value = "09 - CRP (Conselho Regional de Psicologia)")]
        Crp = 9,

        [EnumMember(Value = "10 - OUT (Outros Conselhos)")]
        Outros = 10,

        [EnumMember(Value = "11 - CRBio (Conselho Regional de Biologia)")]
        Crbio = 11,

        [EnumMember(Value = "12 - CRBM (Conselho Regional de Biomedicina)")]
        Crbm = 12,

        [EnumMember(Value = "13 - CREF (Conselho Regional de Educação Física)")]
        Cref = 13,

        [EnumMember(Value = "14 - CRMV (Conselho Regional de Medicina Veterinária)")]
        Crmv = 14,

        [EnumMember(Value = "15 - CRTR (Conselho Regional de Técnicos em Radiologia)")]
        Crtr = 15
    }
}
