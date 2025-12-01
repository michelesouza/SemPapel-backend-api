namespace AtendimentoSemPapel.WebApi.Dtos.RespostaPadrao;

public class ResultadoComPaginacaoDto<T>
{
    #region Propriedades

    public int Total { get; set; }
    public int TotalPaginas { get; set; }
    public int Pagina { get; set; }
    public int TamanhoPagina { get; set; }
    public bool PossuiPaginaAnterior => Pagina > 1;
    public bool PossuiProximaPagina => Pagina < TotalPaginas;
    public IEnumerable<T>? Resultado { get; set; }

    #endregion


    #region Construtores

    public ResultadoComPaginacaoDto()
    {

    }

    public ResultadoComPaginacaoDto(IEnumerable<T>? result, int totalPaginas, int totalLinhas, int pagina, int tamanhoPagina)
    {
        TotalPaginas = totalPaginas;
        Total = totalLinhas;
        Resultado = result;
        Pagina = pagina;
        TamanhoPagina = tamanhoPagina;
    }

    #endregion
}
