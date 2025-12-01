namespace AtendimentoSemPapel.WebApi.Services.Report
{
    public interface IReportService
    {
        byte[] GeneratePdfFromObject<T>(T reportData, string reportName);

    }

}
