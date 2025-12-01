namespace AtendimentoSemPapel.WebApi.Models.Prestador;
public class PrestadorModel
{
    public string prestadorCodigo { get; set; }
    public string dc_cgc_cpf { get; set; }
    public string sr_endcobranca { get; set; }
    public string ds_endereco { get; set; }
    public string cd_estado { get; set; }
    public string gm_lat { get; set; }
    public string gm_long { get; set; }
    public string cd_cbo { get; set; }
    public string cd_cnes { get; set; }
    public int count_unidades { get; set; }
    public int programaId { get; set; }
    public string programaNome { get; set; }
    public int prestadorFilialId { get; set; }
    public string ds_filial { get; set; }
}
