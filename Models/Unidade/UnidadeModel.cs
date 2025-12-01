namespace AtendimentoSemPapel.WebApi.Models;

public class UnidadeModel
{
    public string cd_prestador { get; set; }
    public string ds_unidade { get; set; }
    public int sr_unidade { get; set; }
    public string cd_cnes { get; set; }
    public string cd_cep { get; set; }
    public string tp_logradouro { get; set; }
    public string en_rua { get; set; }
    public string en_numero { get; set; }
    public string en_complemento { get; set; }
    public string en_bairro { get; set; }
    public string en_cidade { get; set; }
    public string en_zona { get; set; }
    public string cd_estado { get; set; }
    public string en_email { get; set; }
    public string gm_lat { get; set; }
    public string gm_long { get; set; }
    public string flagatende { get; set; }
}
