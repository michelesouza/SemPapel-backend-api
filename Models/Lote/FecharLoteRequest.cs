namespace AtendimentoSemPapel.WebApi.Models.Lote;
public class FecharLoteRequest
{
    public List<int> Ids { get; set; } = new();
    public string Tipo { get; set; }
    public string Cd_Prestador { get; set; }
    public string ValorTotal { get; set; }
}
