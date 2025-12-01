namespace AtendimentoSemPapel.WebApi.Models.HistoricoMedicoProcedimento;

public class HistoricoMedicoProcedimento
{
    public int GuiaID { get; set; }
    public int CodigoPrestador { get; set; }
    public string UFConselho { get; set; }
    public string Conselho { get; set; }
    public string NumeroConselho { get; set; }
    public string Solicitante { get; set; }
    public string NumeroProcedimento { get; set; }
    public string DescricaoProcedimento { get; set; }

    public HistoricoMedicoProcedimento()
    {

    }
}
