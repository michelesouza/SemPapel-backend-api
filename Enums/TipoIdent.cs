using System.Runtime.Serialization;

namespace AtendimentoSemPapel.WebApi.Enums
{
    public enum TipoIdent
    {
        [EnumMember(Value = "01 - Tarja magnética")]
        TarjaMagnetica = 1,

        [EnumMember(Value = "02 - Código de barras")]
        CodigoBarras = 2,

        [EnumMember(Value = "03 - Cartão de identificação físico")]
        CartaoIdentificacaoFisico = 3,

        [EnumMember(Value = "04 - QR Code")]
        QRCode = 4,

        [EnumMember(Value = "05 - Impressão digital")]
        ImpressaoDigital = 5,

        [EnumMember(Value = "06 - Leitura facial")]
        LeituraFacial = 6,

        [EnumMember(Value = "07 - Leitura de íris")]
        LeituraIris = 7,

        [EnumMember(Value = "08 - Leitura da geometria da mão")]
        LeituraGeometriaMao = 8,

        [EnumMember(Value = "09 - Cartão de identificação virtual")]
        CartaoIdentificacaoVirtual = 9
    }
}
