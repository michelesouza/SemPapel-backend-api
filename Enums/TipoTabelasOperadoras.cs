using System.Runtime.Serialization;

namespace AtendimentoSemPapel.WebApi.Enums
{
    public enum TipoTabelasOperadoras
    {
        [EnumMember(Value = "18 - TUSS - Taxas hospitalares, diárias e gases medicinais")]
        TussTaxasHospitalares = 18,

        [EnumMember(Value = "19 - TUSS - Materiais")]
        TussMateriais = 19,

        [EnumMember(Value = "20 - TUSS - Medicamentos")]
        TussMedicamentos = 20,

        [EnumMember(Value = "22 - TUSS - Procedimentos e eventos em saúde (medicina, odonto e demais áreas de saúde)")]
        TussProcedimentosEventos = 22,

        [EnumMember(Value = "90 - Reservado / não documentado")]
        Codigo90 = 90,

        [EnumMember(Value = "98 - Reservado / não documentado")]
        Codigo98 = 98,

        [EnumMember(Value = "00 - Tabela Própria das Operadoras")]
        TabelaPropriaOperadora = 0
    }
}
