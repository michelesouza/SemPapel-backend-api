using AtendimentoSemPapel.Models.Guia;
using AtendimentoSemPapel.WebApi.Domain;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Atendimento;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Medico;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Prestador;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Procedimentos;
using AtendimentoSemPapel.WebApi.Dtos.Responses.Guia;
using AtendimentoSemPapel.WebApi.Enums;
using AtendimentoSemPapel.WebApi.Models.Beneficiario;
using AtendimentoSemPapel.WebApi.Models.Medicos;
using AtendimentoSemPapel.WebApi.Models.Prestador;
using AtendimentoSemPapel.WebApi.Models.Procedimento;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Xml.Linq;

namespace AtendimentoSemPapel.WebApi.Application.Services
{
    public class GuiaSpSadtAppService : IGuiaSpSadtAppService
    {
        private readonly IGuiaAtendimentoRepository _guia;
        private readonly ITransformarGuiaTiss _transformar;
        private readonly ITokenRepository _token;


        public GuiaSpSadtAppService(
            IGuiaAtendimentoRepository guia,
            ITransformarGuiaTiss transformar,
            ITokenRepository token)
        {
            _guia = guia;
            _transformar = transformar;
            _token = token;
        }

        public async Task<GuiaResponse> ProcessarAsync(GerarAtedimentoRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Token))
                throw new ValidationException("Token é obrigatório.");

            var tokenValido = await _token.ConferirToken(request.Beneficiario.CdTitulo, request.Token);
            if (tokenValido.Count <= 0)
                throw new ValidationException("TOKEN INVÁLIDO.");

            var (beneficiario, medico, procedimento, prestador) = await ValidarDadosGuiaAsync(request);
            var ob = await MontarGuia(beneficiario, medico, procedimento, prestador, 0, request.Token, request);
            var xml = GerarXmlTissSpSadt(ob);
            request.Xml = xml.ToString(SaveOptions.DisableFormatting);

            var numeroGuiaGerado = await _guia.PostGuiaAsync(request);

            if (numeroGuiaGerado == null)
                throw new ValidationException("Erro ao gerar número de guia. Verifique os dados informados.");


            ob.guideNumber = numeroGuiaGerado.FirstOrDefault().GuiaNumero;
            ob.guideId = Convert.ToInt16(numeroGuiaGerado.FirstOrDefault().GuiaId);
            ob.guideXML = GerarXmlTissSpSadt(ob).ToString();
            await _guia.AlterarXml(ob);


            return new GuiaResponse
            {
                NumeroGuiaGerado = numeroGuiaGerado?.FirstOrDefault()?.GuiaId.ToString(),
                StatusGuia = "valida"
            };
        }
        private async Task<(BeneficiarioModel beneficiario, MedicosModel medico, ProcedimentoModel procedimento, PrestadorModels prestador)>
            ValidarDadosGuiaAsync(GerarAtedimentoRequest request)
        {

            var gerarAtendimento = new
            {
                cd_prestador = request.cd_prestador,
                nr_credencial = request.Beneficiario?.CdTitulo,
                nr_documento = request.Beneficiario?.Cpf,
                SiglaUF = request.Medico?.Uf,
                Crm = request.Medico?.Crm,
                NomeMedico = request.Medico?.Nome,
                cd_externoProcedimento = request.Procedimento?.FirstOrDefault()?.CdExterno,
                valorProcedimento = request.Procedimento?.FirstOrDefault()?.Valor,
                nomeBeneficiario = request.Beneficiario.DsPessoa
            };

            // Beneficiário
            var beneficiarioFiltro = new BeneficiarioFilter
            {
                cdtitulo = gerarAtendimento.nr_credencial,
                idfilial = 1,
                nome = gerarAtendimento.nomeBeneficiario
            };
            var beneficiario = (await _transformar.GetBeneficiario(beneficiarioFiltro))
                                    ?.Where(b => b.ds_pessoa.Contains(beneficiarioFiltro.nome, StringComparison.OrdinalIgnoreCase))
                                    .ToList().FirstOrDefault();

            if (beneficiario is null)
                throw new ValidationException("Beneficiário não encontrado.");
            if (beneficiario.status?.ToUpperInvariant() == "INATIVO")
                throw new ValidationException("Beneficiário inativo.");

            beneficiario.cd_titulo = beneficiario.cd_titulo + beneficiario.sq_beneficiario;

      
            // Médico
            var medicoReq = new MedicoRequest { Crm = gerarAtendimento.Crm, SiglaUF = gerarAtendimento.SiglaUF, Nome = gerarAtendimento.NomeMedico };
            var medico = (await _transformar.GetMedicos(medicoReq, request.cd_prestador))?.FirstOrDefault()
                ?? new MedicosModel
                {
                    Nome = medicoReq.Nome,
                    Crm = medicoReq.Crm,
                    Staff = false,
                    Cpf = "99999999999",
                    AtendeTelemed = 'N',
                    FlagAtende = false
                };

            // Procedimento
            var procReq = new ProcedimentoRequest { cd_prestador = gerarAtendimento.cd_prestador, cd_externo = gerarAtendimento.cd_externoProcedimento };
            var procedimento = (await _transformar.GetProcedimento(procReq, beneficiario.cd_titulo))?.FirstOrDefault();
            if (procedimento is null || string.IsNullOrWhiteSpace(procedimento.cd_externo))
                throw new ValidationException("Procedimento inválido para o prestador.");

            // Prestador
            var prestReq = new PrestadorRequest { Cd_Prestador = gerarAtendimento.cd_prestador };
            var prestador = (await _transformar.GetPrestador(prestReq))?.FirstOrDefault();
            if (prestador is null || string.IsNullOrWhiteSpace(prestador.CdPrestador))
                throw new ValidationException("Prestador inválido.");

            return (beneficiario, medico, procedimento, prestador);
        }



        private async Task<GuiaAtendimentoObj> MontarGuia(BeneficiarioModel beneficiario, MedicosModel medico, ProcedimentoModel procedimento, PrestadorModels prestador, int numeroGuia, string token, GerarAtedimentoRequest request)
        {
            var procedimentos = request.Procedimento?.Select(item => new ProcedimentoTissObj
            {
                hourStart = DateTime.Now.ToString("HH:mm"),
                hourStop = DateTime.Now.ToString("HH:mm"),
                tableNumber = "00",
                dateExecution = item.Data?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd"),
                procedureNumber = item.CdExterno,
                procedureAmount = item.QtSolicitado ?? 1,
                procedureDescription = item.DsExterno,
                reductionAccretion = "0",
                priceUnit = "0",
                priceTotal = item.Valor.Replace("R$", "").Replace(",", ".")
            }).ToList() ?? new List<ProcedimentoTissObj>();

            decimal totalProcedimentos = procedimentos.Sum(p => decimal.Parse(p.priceTotal));
            var random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var codigo = new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
            var dataHoraToken = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            var uf = (int)Enum.Parse<UF>(medico.Uf);

            var obj = new GuiaAtendimentoObj
            {
                lotId = 0,
                providerId = prestador.CdPrestador,
                providerUnidadeId = null,
                guideOrgimId = 0,
                providerLoginId = 0,
                guideId = numeroGuia,
                guideTypeId = 1,
                guideStatusId = 0,
                guideProcedureOk = 0,
                guideBatchClosure = 1,
                guideCheckingStatus = 0,
                lotNumber = null,
                guideXML = null,
                guideANS = "359661",
                guideToken = token,
                guideNumber = numeroGuia.ToString(),
                guideNumberHealth = "",
                guideNumberPrincipal = null,
                guideInvoice = null,
                guideDayCare = DateTime.Now.ToString("yyyy-MM-dd"),
                guidePassword = "",
                guideDateIssuance = null,
                guideBeneficiaryRN = "N",
                guideBeneficiaryName = beneficiario.ds_pessoa ?? "",
                guideBeneficiaryNumber = beneficiario.cd_titulo ?? "",
                guideBeneficiaryNumberCNS = "",
                guideBeneficiaryNumberCompanion = null,
                guideBeneficiaryCompanionRG = null,
                guideBeneficiaryCompanionName = null,
                guideBeneficiaryCompanionType = null,
                guideRequestorName = "NAO INFORMADO",
                guideRequestorCode = "00000000",
                guideRequestorCodeType = "codigoPrestadorNaOperadora",
                guideRequestorCharaterService = "1",
                guideRequestorClinicalIndication = "",
                guideRequestorProfName = medico?.Nome,
                guideRequestorProfAdviceUF = uf.ToString(),
                guideRequestorProfAdviceCBOS = "999999",
                guideRequestorProfAdviceNumber = medico?.Crm,
                guideRequestorProfAdviceAcronym = "6",
                guidePerformerName = prestador.DsFilial,
                guidePerformerCode = prestador.CdPrestador,
                guidePerformerCNES = prestador.CdCnes,
                guidePerformerCodeType = "codigoPrestadorNaOperadora",
                guidePerformerProfName = medico?.Nome,
                guidePerformerProfCode = null,
                guidePerformerProfAdviceUF = uf.ToString(),
                guidePerformerProfAdviceCBOS = "999999",
                guidePerformerProfAdviceNumber = medico?.Crm,
                guidePerformerProfAdviceAcronym = "6",
                guideLocalContractorCode = null,
                guideLocalContractorCNES = "999999",
                guideLocalContractorName = null,
                guideLocalContractorCodeType = null,
                guideDateStopBilling = null,
                guideDateStartBilling = null,
                guideQueryType = "",
                guideServiceType = "04",
                guideClosingReason = "",
                guideIndicationCrahs = "9",
                guideObservation = string.IsNullOrEmpty(token)
                ? "Guia gerada no Atendimento sem papel sem a validação do associado."
                : $"Guia Gerado no Atendimento sem papel, token={token} - {dataHoraToken} e o código gerado foi {codigo}",
                guideDateAuthorization = "",
                guideRequestorDate = "",
                guidePasswordExpiration = "",
                guideTableNumber = null,
                guideProcedureNumber = procedimentos.FirstOrDefault()?.procedureNumber,
                guidePriceGrandTotalFormat = null,
                guideDocument = "",
                guideDocumentGed = "",
                guideDocumentName = "",
                guidePriceProcedure = totalProcedimentos,
                guidePriceDaily = 0,
                guidePriceRatesRents = 0,
                guidePriceMaterials = 0,
                guidePriceMedicines = 0,
                guidePriceOPME = 0,
                guidePriceMedicinalGases = 0,
                guidePriceGrandTotal = totalProcedimentos.ToString(),
                guideBlocked = false,
                guidePerformerProfRede = false,
                guideBeneficiaryToken = token,
                guideDelete = false,
                guideProcedures = [],
                guideOtherExpenses = [],
                procedureMembers = []
            };

            obj.guideProcedures = procedimentos;

            return obj;

        }
        public static XElement GerarXmlTissSPADT(GuiaAtendimentoObj guia)
        {
            var ptBR = new CultureInfo("pt-BR");

            // 1) Soma dos procedimentos (priceTotal; se vazio, calcula por unit*qtd - redução)
            var totalProcedimentos = (guia.guideProcedures ?? Enumerable.Empty<ProcedimentoTissObj>())
                .Sum(p =>
                {
                    var sTotal = (p.priceTotal ?? "").Replace("R$", "", StringComparison.OrdinalIgnoreCase).Trim();
                    if (!decimal.TryParse(sTotal, NumberStyles.Any, ptBR, out var total) &&
                        !decimal.TryParse(sTotal, NumberStyles.Any, CultureInfo.InvariantCulture, out total))
                    {
                        var sUnit = (p.priceUnit ?? "").Replace("R$", "", StringComparison.OrdinalIgnoreCase).Trim();
                        if (!decimal.TryParse(sUnit, NumberStyles.Any, ptBR, out var unit) &&
                            !decimal.TryParse(sUnit, NumberStyles.Any, CultureInfo.InvariantCulture, out unit))
                            unit = 0m;

                        var sQtd = p.procedureAmount != null ? p.procedureAmount.ToString() : "0";
                        if (!int.TryParse(sQtd, out var qtd)) qtd = 0;

                        var sRed = (p.reductionAccretion ?? "").Replace("R$", "", StringComparison.OrdinalIgnoreCase).Trim();
                        if (!decimal.TryParse(sRed, NumberStyles.Any, ptBR, out var red) &&
                            !decimal.TryParse(sRed, NumberStyles.Any, CultureInfo.InvariantCulture, out red))
                            red = 0m;

                        total = unit * qtd;
                        if (red != 0m) total -= total * red;
                    }
                    return total;
                });

            // 2) Soma das Outras Despesas (ex.: gases medicinais)
            var totalDespesas = (guia.guideOtherExpenses ?? Enumerable.Empty<OutrosProcedimentosObj>())
                .Sum(e =>
                {
                    var s = (e.expensesPriceTotal ?? "").Replace("R$", "", StringComparison.OrdinalIgnoreCase).Trim();
                    if (!decimal.TryParse(s, NumberStyles.Any, ptBR, out var v) &&
                        !decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out v))
                        v = 0m;
                    return v;
                });

            // 3) Preenche os agregados
            guia.guidePriceProcedure = totalProcedimentos;
            guia.guidePriceMedicinalGases = totalDespesas;

            var grandTotalDecimal =
                  guia.guidePriceProcedure
                + guia.guidePriceDaily
                + guia.guidePriceRatesRents
                + guia.guidePriceMaterials
                + guia.guidePriceMedicines
                + guia.guidePriceOPME
                + guia.guidePriceMedicinalGases;

            guia.guidePriceGrandTotal = grandTotalDecimal.ToString("0.00", CultureInfo.InvariantCulture);

            var ns = XNamespace.Get("http://www.w3.org/2001/XMLSchema");
            var xsi = XNamespace.Get("http://www.w3.org/2001/XMLSchema-instance");

            var xml = new XElement("guiaAtendimentoObj",
                new XAttribute(XNamespace.Xmlns + "xsd", ns),
                new XAttribute(XNamespace.Xmlns + "xsi", xsi),

                new XElement("lotId", guia.lotId),
                new XElement("lotStatusId", guia.lotStatusId),
                new XElement("providerId", guia.providerId),
                new XElement("guideOrgimId", guia.guideOrgimId),
                new XElement("providerLoginId", guia.providerLoginId),
                new XElement("guideId", guia.guideId),
                new XElement("guideTypeId", guia.guideTypeId),
                new XElement("guideStatusId", guia.guideStatusId),
                new XElement("guideProcedureOk", guia.guideProcedureOk),
                new XElement("guideBatchClosure", guia.guideBatchClosure),
                new XElement("guideCheckingStatus", guia.guideCheckingStatus),
                new XElement("lotNumber", guia.lotNumber),
                new XElement("guideANS", guia.guideANS),
                new XElement("guideToken", guia.guideToken),
                new XElement("guideNumber", guia.guideNumber),
                new XElement("guideNumberHealth", guia.guideNumberHealth ?? string.Empty),
                new XElement("guidePassword", guia.guidePassword ?? string.Empty),

                new XElement("guideBeneficiaryRN", guia.guideBeneficiaryRN),
                new XElement("guideBeneficiaryName", guia.guideBeneficiaryName),
                new XElement("guideBeneficiaryNumber", guia.guideBeneficiaryNumber),
                new XElement("guideBeneficiaryNumberCNS", guia.guideBeneficiaryNumberCNS ?? string.Empty),

                new XElement("guideRequestorName", guia.guideRequestorName),
                new XElement("guideRequestorCode", guia.guideRequestorCode),
                new XElement("guideRequestorCodeType", guia.guideRequestorCodeType),
                new XElement("guideRequestorCharaterService", guia.guideRequestorCharaterService),
                new XElement("guideRequestorClinicalIndication", guia.guideRequestorClinicalIndication ?? string.Empty),
                new XElement("guideRequestorProfName", guia.guideRequestorProfName),
                new XElement("guideRequestorProfAdviceUF", guia.guideRequestorProfAdviceUF),
                new XElement("guideRequestorProfAdviceCBOS", guia.guideRequestorProfAdviceCBOS),
                new XElement("guideRequestorProfAdviceNumber", guia.guideRequestorProfAdviceNumber),
                new XElement("guideRequestorProfAdviceAcronym", guia.guideRequestorProfAdviceAcronym),

                new XElement("guidePerformerName", guia.guidePerformerName),
                new XElement("guidePerformerCode", guia.guidePerformerCode),
                new XElement("guidePerformerCNES", guia.guidePerformerCNES),
                new XElement("guidePerformerCodeType", guia.guidePerformerCodeType),

                new XElement("guideQueryType", guia.guideQueryType ?? string.Empty),
                new XElement("guideServiceType", guia.guideServiceType),
                new XElement("guideClosingReason", guia.guideClosingReason ?? string.Empty),
                new XElement("guideIndicationCrahs", guia.guideIndicationCrahs),
                new XElement("guideObservation", guia.guideObservation ?? string.Empty),

                new XElement("guideDateAuthorization", guia.guideDateAuthorization ?? string.Empty),
                new XElement("guideRequestorDate", guia.guideRequestorDate ?? string.Empty),
                new XElement("guidePasswordExpiration", guia.guidePasswordExpiration ?? string.Empty),
                new XElement("guideDocument", guia.guideDocument ?? string.Empty),
                new XElement("guideDocumentGed", guia.guideDocumentGed ?? string.Empty),
                new XElement("guideDocumentName", guia.guideDocumentName ?? string.Empty),

                // Procedimentos
                new XElement("guideProcedures",
                    (guia.guideProcedures ?? Enumerable.Empty<ProcedimentoTissObj>())
                        .Select(p => new XElement("procedimentosObj",
                            new XElement("hourStart", p.hourStart),
                            new XElement("hourStop", p.hourStop),
                            new XElement("tableNumber", p.tableNumber),
                            new XElement("dateExecution", p.dateExecution),
                            new XElement("procedureNumber", p.procedureNumber),
                            new XElement("procedureAmount", p.procedureAmount),
                            new XElement("procedureDescription", p.procedureDescription ?? string.Empty),
                            new XElement("reductionAccretion", p.reductionAccretion.Replace("R$", "").Replace(",", ".")),
                            new XElement("priceUnit", p.priceUnit.Replace("R$", "").Replace(",", ".")),
                            new XElement("priceTotal", p.priceTotal.Replace("R$", "").Replace(",", "."))
                        ))
                ),

                new XElement("guideOtherExpenses",
                    (guia.guideOtherExpenses ?? Enumerable.Empty<OutrosProcedimentosObj>())
                        .Select(e => new XElement("outrosProcedimentosObj",
                            new XElement("expensesType", e.expensesType),
                            new XElement("expensesDate", e.expensesDate),
                            new XElement("expensesHourStart", e.expensesHourStart),
                            new XElement("expensesHourStop", e.expensesHourStop),
                            new XElement("expensesUnit", e.expensesUnit),
                            new XElement("expensesTableNumber", e.expensesTableNumber),
                            new XElement("expensesProcedureNumber", e.expensesProcedureNumber),
                            new XElement("expensesProcedureAmount", e.expensesProcedureAmount),
                            new XElement("expensesReductionAccretion", e.expensesReductionAccretion),
                            new XElement("expensesProcedureDescription", e.expensesProcedureDescription ?? string.Empty),
                            new XElement("expensesMaker", e.expensesMaker ?? string.Empty),
                            new XElement("expensesANVISA", e.expensesANVISA ?? string.Empty),
                            new XElement("expensesAuthorization", e.expensesAuthorization ?? string.Empty),
                            new XElement("expensesPriceUnit", e.expensesPriceUnit.Replace("R$", "").Replace(",", ".")),
                            new XElement("expensesPriceTotal", e.expensesPriceTotal.Replace("R$", "").Replace(",", "."))
                        ))
                ),

                // Totais
                new XElement("guidePriceProcedure", guia.guidePriceProcedure.ToString("0.00", CultureInfo.InvariantCulture)),
                new XElement("guidePriceDaily", guia.guidePriceDaily.ToString("0.00", CultureInfo.InvariantCulture)),
                new XElement("guidePriceRatesRents", guia.guidePriceRatesRents.ToString("0.00", CultureInfo.InvariantCulture)),
                new XElement("guidePriceMaterials", guia.guidePriceMaterials.ToString("0.00", CultureInfo.InvariantCulture)),
                new XElement("guidePriceMedicines", guia.guidePriceMedicines.ToString("0.00", CultureInfo.InvariantCulture)),
                new XElement("guidePriceOPME", guia.guidePriceOPME.ToString("0.00", CultureInfo.InvariantCulture)),
                new XElement("guidePriceMedicinalGases", guia.guidePriceMedicinalGases.ToString("0.00", CultureInfo.InvariantCulture)),
                new XElement("guidePriceGrandTotal", guia.guidePriceGrandTotal),

                new XElement("guideBlocked", guia.guideBlocked.ToString().ToLower()),
                new XElement("guidePerformerProfRede", guia.guidePerformerProfRede.ToString().ToLower()),
                new XElement("guideDelete", guia.guideDelete.ToString().ToLower())
            );

            return xml;
        }

        public static XElement GerarXmlTissSpSadt(GuiaAtendimentoObj guia)
        {
            var ns = XNamespace.Get("http://www.w3.org/2001/XMLSchema");
            var xsi = XNamespace.Get("http://www.w3.org/2001/XMLSchema-instance");

            var xml = new XElement("guiaAtendimentoObj",
                new XAttribute(XNamespace.Xmlns + "xsd", ns),
                new XAttribute(XNamespace.Xmlns + "xsi", xsi),

                new XElement("lotId", guia.lotId),
                new XElement("lotStatusId", guia.lotStatusId),
                new XElement("providerId", guia.providerId),
                new XElement("guideOrgimId", guia.guideOrgimId),
                new XElement("providerLoginId", guia.providerLoginId),
                new XElement("guideId", guia.guideId),
                new XElement("guideTypeId", guia.guideTypeId),
                new XElement("guideStatusId", guia.guideStatusId),
                new XElement("guideProcedureOk", guia.guideProcedureOk),
                new XElement("guideBatchClosure", guia.guideBatchClosure),
                new XElement("guideCheckingStatus", guia.guideCheckingStatus),
                new XElement("lotNumber", guia.lotNumber),
                new XElement("guideANS", guia.guideANS),
                new XElement("guideToken", guia.guideToken),
                new XElement("guideNumber", guia.guideNumber),
                new XElement("guideNumberHealth", guia.guideNumberHealth ?? string.Empty),
                new XElement("guidePassword", guia.guidePassword ?? string.Empty),

                new XElement("guideBeneficiaryRN", guia.guideBeneficiaryRN),
                new XElement("guideBeneficiaryName", guia.guideBeneficiaryName),
                new XElement("guideBeneficiaryNumber", guia.guideBeneficiaryNumber),
                new XElement("guideBeneficiaryNumberCNS", guia.guideBeneficiaryNumberCNS ?? string.Empty),

                new XElement("guideRequestorName", guia.guideRequestorName),
                new XElement("guideRequestorCode", guia.guideRequestorCode),
                new XElement("guideRequestorCodeType", guia.guideRequestorCodeType),
                new XElement("guideRequestorCharaterService", guia.guideRequestorCharaterService),
                new XElement("guideRequestorClinicalIndication", guia.guideRequestorClinicalIndication ?? string.Empty),
                new XElement("guideRequestorProfName", guia.guideRequestorProfName),
                new XElement("guideRequestorProfAdviceUF", guia.guideRequestorProfAdviceUF),
                new XElement("guideRequestorProfAdviceCBOS", guia.guideRequestorProfAdviceCBOS),
                new XElement("guideRequestorProfAdviceNumber", guia.guideRequestorProfAdviceNumber),
                new XElement("guideRequestorProfAdviceAcronym", guia.guideRequestorProfAdviceAcronym),

                new XElement("guidePerformerName", guia.guidePerformerName),
                new XElement("guidePerformerCode", guia.guidePerformerCode),
                new XElement("guidePerformerCNES", guia.guidePerformerCNES),
                new XElement("guidePerformerCodeType", guia.guidePerformerCodeType),

                new XElement("guideQueryType", guia.guideQueryType ?? string.Empty),
                new XElement("guideServiceType", guia.guideServiceType),
                new XElement("guideClosingReason", guia.guideClosingReason ?? string.Empty),
                new XElement("guideIndicationCrahs", guia.guideIndicationCrahs),
                new XElement("guideObservation", guia.guideObservation ?? string.Empty),

                new XElement("guideDateAuthorization", guia.guideDateAuthorization ?? string.Empty),
                new XElement("guideRequestorDate", guia.guideRequestorDate ?? string.Empty),
                new XElement("guidePasswordExpiration", guia.guidePasswordExpiration ?? string.Empty),
                new XElement("guideDocument", guia.guideDocument ?? string.Empty),
                new XElement("guideDocumentGed", guia.guideDocumentGed ?? string.Empty),
                new XElement("guideDocumentName", guia.guideDocumentName ?? string.Empty),

                new XElement("guideProcedures",
                    (guia.guideProcedures ?? Enumerable.Empty<ProcedimentoTissObj>())
                        .Select(p => new XElement("procedimentosObj",
                            new XElement("hourStop", p.hourStop),
                            new XElement("hourStart", p.hourStart),
                            new XElement("tableNumber", p.tableNumber),
                            new XElement("dateExecution", p.dateExecution),
                            new XElement("procedureNumber", p.procedureNumber),
                            new XElement("procedureAmount", p.procedureAmount),
                            new XElement("procedureDescription", p.procedureDescription ?? string.Empty),
                            new XElement("reductionAccretion", p.reductionAccretion.Replace("R$", "").Replace(",", ".")),
                            new XElement("priceUnit", p.priceUnit.Replace("R$", "").Replace(",", ".")),
                            new XElement("priceTotal", p.priceTotal.Replace("R$", "").Replace(",", "."))
                        ))
                ),

                new XElement("guideOtherExpenses", guia.guideOtherExpenses),
                new XElement("guidePriceProcedure", guia.guidePriceProcedure),
                new XElement("guidePriceDaily", guia.guidePriceDaily),
                new XElement("guidePriceRatesRents", guia.guidePriceRatesRents),
                new XElement("guidePriceMaterials", guia.guidePriceMaterials),
                new XElement("guidePriceMedicines", guia.guidePriceMedicines),
                new XElement("guidePriceOPME", guia.guidePriceOPME),
                new XElement("guidePriceMedicinalGases", guia.guidePriceMedicinalGases),
                new XElement("guidePriceGrandTotal", guia.guidePriceGrandTotal),

                new XElement("guideBlocked", guia.guideBlocked.ToString().ToLower()),
                new XElement("guidePerformerProfRede", guia.guidePerformerProfRede.ToString().ToLower()),
                new XElement("guideDelete", guia.guideDelete.ToString().ToLower()),
                new XElement("guideProcess", guia.guideProcess ?? string.Empty)
            );

            return xml;
        }

        public async Task<GuiaResponse> ProcessarGuiaImpressaoAsync(GerarAtedimentoRequest request)
        {
            request.Token = string.Empty;
            var (beneficiario, medico, procedimento, prestador) = await ValidarDadosGuiaAsync(request);
            var ob = await MontarGuia(beneficiario, medico, procedimento, prestador, 0, request.Token, request);
            var xml = GerarXmlTissSpSadt(ob);
            request.Xml = xml.ToString(SaveOptions.DisableFormatting);

            var numeroGuiaGerado = await _guia.PostGuiaAsync(request);

            if (numeroGuiaGerado == null)
                throw new ValidationException("Erro ao gerar número de guia. Verifique os dados informados.");


            ob.guideNumber = numeroGuiaGerado.FirstOrDefault().GuiaNumero;
            ob.guideId = Convert.ToInt16(numeroGuiaGerado.FirstOrDefault().GuiaId);
            ob.guideXML = GerarXmlTissSpSadt(ob).ToString();
            await _guia.AlterarXml(ob);

            return new GuiaResponse
            {
                NumeroGuiaGerado = numeroGuiaGerado?.FirstOrDefault()?.GuiaId.ToString(),
                StatusGuia = "valida"
            };
        }


    }
}
