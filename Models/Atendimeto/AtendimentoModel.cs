namespace AtendimentoSemPapel.WebApi.Models.Atendimeto;

public class AtendimentoModel
{
    public int? GuiaId { get; set; }
    public int? LoteId { get; set; }
    //public int? PrestadorId { get; set; }
    //public int? PrestadorLoginId { get; set; }
    //public string PrestadorUnidadeId { get; set; }
    //public string GuiaToken { get; set; }
    //public string GuiaNumero { get; set; }
    //public string GuiaNumeroOperadora { get; set; }
    public int GuiaTipoId { get; set; }
    public int GuiaStatusId { get; set; }
    public string GuiaBeneficiario { get; set; }
    public string GuiaBeneficiarioCartao { get; set; }
    //public int GuiaBeneficiarioCheckinStatusId { get; set; }
    public decimal GuiaValor { get; set; }
    public DateTime GuiaData { get; set; }
    public string GuiaXml { get; set; }
    public bool GuiaDeletada { get; set; }
    public int GuiaOrigemId { get; set; }
    public string GuiaBeneficiarioToken { get; set; }
    public DateTime? Created { get; set; }
    public DateTime? Updated { get; set; }
    public int GuiaPrinted { get; set; }
    public string UpdatedBy { get; set; }
    public string Observation { get; set; }

}
