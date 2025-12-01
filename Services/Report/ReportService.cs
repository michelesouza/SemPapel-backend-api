using Microsoft.Extensions.Hosting;
using Microsoft.Reporting.NETCore;
using System.Collections.Generic;
using System.IO;

namespace AtendimentoSemPapel.WebApi.Services.Report
{
    public class ReportService : IReportService
    {
        private readonly IHostEnvironment _env;
        public ReportService(IHostEnvironment env)
        {
            _env = env;
        }

        /// <summary>
        /// Gera um PDF a partir de um objeto de relatório fortemente tipado.
        /// </summary>
        /// <typeparam name="T">Tipo do modelo de dados do relatório</typeparam>
        /// <param name="reportData">Instância do modelo contendo todos os dados</param>
        /// <param name="reportName">Nome do arquivo RDLC (sem extensão)</param>
        /// <returns>Array de bytes representando o PDF gerado</returns>
        public byte[] GeneratePdfFromObject<T>(T reportData, string reportName)
        {
            // 1) Caminho do .rdlc em /Reports/{reportName}.rdlc
            var reportPath = Path.Combine(_env.ContentRootPath, "Reports", $"{reportName}.rdlc");
            if (!File.Exists(reportPath))
                throw new FileNotFoundException($"Relatório não encontrado em {reportPath}");

            var localReport = new LocalReport
            {
                ReportPath = reportPath
            };

            // 2) Converte o objeto em uma lista, para alimentar como DataSource
            var dataList = new List<T> { reportData };
            localReport.DataSources.Add(new ReportDataSource(typeof(T).Name, dataList));

            // 3) Renderiza como PDF
            string mimeType, encoding, fileExt;
            string[] streams;
            Warning[] warnings;

            var pdfBytes = localReport.Render(
                format: "PDF",
                deviceInfo: null,
                pageCountMode: PageCountMode.Actual,
                mimeType: out mimeType,
                encoding: out encoding,
                fileNameExtension: out fileExt,
                streams: out streams,
                warnings: out warnings
            );

            return pdfBytes;
        }
    }
}
