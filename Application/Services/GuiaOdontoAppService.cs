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
using Azure.Core;
using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Xml.Linq;

namespace AtendimentoSemPapel.WebApi.Application.Services
{
    public class GuiaOdontoAppService : IGuiaOdontoAppService
    {
        private readonly IGuiaAtendimentoRepository _guia;
        private readonly ITransformarGuiaTiss _transformar;
        private readonly ITokenRepository _token;

        public GuiaOdontoAppService(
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
            var ob = await MontarGuiaOdontoAsyn(beneficiario, medico, procedimento, prestador, 0, request.Token, request);
            var xml = GerarXmlTissOdonto(ob);
            request.Xml = xml.ToString(SaveOptions.DisableFormatting);

            var numeroGuiaGerado = await _guia.PostGuiaAsync(request);

            if (numeroGuiaGerado == null)
                throw new ValidationException("Erro ao gerar número de guia. Verifique os dados informados.");


            ob.guideNumber = numeroGuiaGerado.FirstOrDefault().GuiaNumero;
            ob.guideId = Convert.ToInt16(numeroGuiaGerado.FirstOrDefault().GuiaId);
            ob.guideXML = GerarXmlTissOdonto(ob).ToString();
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

            var beneficiarioFiltro = new BeneficiarioFilter
            {
                cdtitulo = gerarAtendimento.nr_credencial,
                idfilial = 1,
                nome = gerarAtendimento.nomeBeneficiario
            };

            var beneficiario = (await _transformar.GetBeneficiario(beneficiarioFiltro))
                                    ?.Where(b => b.ds_pessoa.Contains(beneficiarioFiltro.nome, StringComparison.OrdinalIgnoreCase))
                                    .FirstOrDefault();

            if (beneficiario is null)
                throw new ValidationException("Beneficiário não encontrado.");
            if (beneficiario.status?.ToUpperInvariant() == "INATIVO")
                throw new ValidationException("Beneficiário inativo.");
 
           beneficiario.cd_titulo = beneficiario.cd_titulo + beneficiario.sq_beneficiario;

            var medReq = new MedicoRequest { Crm = gerarAtendimento.Crm, SiglaUF = gerarAtendimento.SiglaUF, Nome = gerarAtendimento.NomeMedico };
            var medico = (await _transformar.GetMedicos(medReq, request.cd_prestador))?.FirstOrDefault()
                ?? new MedicosModel
                {
                    Nome = medReq.Nome,
                    Crm = medReq.Crm,
                    Staff = false,
                    Cpf = "99999999999",
                    AtendeTelemed = 'N',
                    FlagAtende = false
                };

            var procReq = new ProcedimentoRequest { cd_prestador = gerarAtendimento.cd_prestador, cd_externo = gerarAtendimento.cd_externoProcedimento };
            var procedimento = (await _transformar.GetProcedimento(procReq, beneficiario.cd_titulo))?.FirstOrDefault();
            if (procedimento is null || string.IsNullOrWhiteSpace(procedimento.cd_externo))
                throw new ValidationException("Procedimento inválido para o prestador.");

            var prestReq = new PrestadorRequest { Cd_Prestador = gerarAtendimento.cd_prestador };
            var prestador = (await _transformar.GetPrestador(prestReq))?.FirstOrDefault();
            if (prestador is null || string.IsNullOrWhiteSpace(prestador.CdPrestador))
                throw new ValidationException("Prestador inválido.");

            return (beneficiario, medico, procedimento, prestador);
        }
        private async Task<GuiaAtendimentoObj> MontarGuiaOdontoAsyn(
            BeneficiarioModel beneficiario,
            MedicosModel medico,
            ProcedimentoModel procedimento,
            PrestadorModels prestador,
            int numeroGuia,
            string token,
            GerarAtedimentoRequest request)
        {
           
          

            var procedimentos = request.Procedimento?.Select(item =>
            {
             
                var codDente =  item.CodDente;
                var codRegiao = item.CodRegiao;
                var denteFace = item.DenteFace;

                var descBase = item.DsExterno ?? string.Empty;
               
                var priceTotal = MoneySanitize(item.Valor); 

                return new ProcedimentoTissObj
                {
                    hourStart = DateTime.Now.ToString("HH:mm"),
                    hourStop = DateTime.Now.ToString("HH:mm"),
                    tableNumber = "00",
                    dateExecution = item.Data?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd"),
                    procedureNumber = item.CdExterno,
                    procedureAmount = item.QtSolicitado ?? 1,
                    procedureDescription = descBase,
                    reductionAccretion = "0",
                    priceUnit = MoneySanitize(item.Valor), 
                    priceTotal = string.IsNullOrWhiteSpace(priceTotal) ? "0" : priceTotal,
                    guideTooth = string.IsNullOrWhiteSpace(codDente) ? null : codDente,
                    guideRegion = string.IsNullOrWhiteSpace(codRegiao) ? null : codRegiao,
                    guideFaces = string.IsNullOrWhiteSpace(denteFace) ? null : denteFace,
                };
            }).ToList() ?? new List<ProcedimentoTissObj>();

            decimal totalProcedimentos = procedimentos.Sum(p => MoneyToDecimal(p.priceTotal));


            var random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var codigo = new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
            var dataHoraToken = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            var uf = (int)Enum.Parse<UF>(medico.Uf);

            var guia = new GuiaAtendimentoObj
            {
                lotId = 0,
                providerId = prestador.CdPrestador,
                guideOrgimId = 1,
                providerLoginId = 0,
                guideId = numeroGuia,
                guideTypeId = 4,
                guideStatusId = 3,
                guideProcedureOk = 1,
                guideBatchClosure = 0,
                guideCheckingStatus = 2,
                guideANS = "359661",
                guideToken = token,
                guideNumber = numeroGuia.ToString(),
                guideBeneficiaryRN = "N",
                guideBeneficiaryName = beneficiario.ds_pessoa,
                guideBeneficiaryNumber = beneficiario.cd_titulo,
                guideRequestorProfName = medico?.Nome,
                guideRequestorProfAdviceUF = uf.ToString(),
                guideRequestorProfAdviceCBOS = "999999",
                guideRequestorProfAdviceNumber = medico?.Crm,
                guideRequestorProfAdviceAcronym = "8",
                guidePerformerName = prestador.DsFilial,
                guidePerformerCode = prestador.CdPrestador,
                guidePerformerCNES = prestador.CdCnes,
                guidePerformerCodeType = "codigoPrestadorNaOperadora",
                guideObservation = string.IsNullOrEmpty(token)
                ? "Guia gerada no Atendimento sem papel sem a validação do associado."
                : $"Guia Gerado no Atendimento sem papel, token={token} - {dataHoraToken} e o código gerado foi {codigo}",
                guideServiceType = "4",

                // Totais
                guidePriceProcedure = totalProcedimentos,
                guidePriceGrandTotal = totalProcedimentos.ToString(CultureInfo.InvariantCulture),

                guideBlocked = false,
                guidePerformerProfRede = true,
                guideDelete = false,
                guideBeneficiaryToken = token ?? string.Empty
            };

            guia.guideProcedures = procedimentos;

            return guia;
        }

        public static XElement GerarXmlTissOdonto(GuiaAtendimentoObj guia)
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

                            // ODONTO 
                            string.IsNullOrWhiteSpace(p.guideTooth) ? null : new XElement("guideTooth", p.guideTooth),
                            string.IsNullOrWhiteSpace(p.guideRegion) ? null : new XElement("guideRegion", p.guideRegion),
                            string.IsNullOrWhiteSpace(p.guideFaces) ? null : new XElement("guideFaces", p.guideFaces),

                            new XElement("reductionAccretion", MoneySanitize(p.reductionAccretion)),
                            new XElement("priceUnit", MoneySanitize(p.priceUnit)),
                            new XElement("priceTotal", MoneySanitize(p.priceTotal))
                        ))
                ),

                new XElement("guideOtherExpenses", guia.guideOtherExpenses),
                new XElement("guidePriceProcedure", guia.guidePriceProcedure.ToString(CultureInfo.InvariantCulture)),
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
            var ob =  await MontarGuiaOdontoAsyn(beneficiario, medico, procedimento, prestador, 0, request.Token, request);
            var xml = GerarXmlTissOdonto(ob);
            request.Xml = xml.ToString(SaveOptions.DisableFormatting);

            var numeroGuiaGerado = await _guia.PostGuiaAsync(request);

            if (numeroGuiaGerado == null)
                throw new ValidationException("Erro ao gerar número de guia. Verifique os dados informados.");


            ob.guideNumber = numeroGuiaGerado.FirstOrDefault().GuiaNumero;
            ob.guideId = Convert.ToInt16(numeroGuiaGerado.FirstOrDefault().GuiaId);
            ob.guideXML = GerarXmlTissOdonto(ob).ToString();
            await _guia.AlterarXml(ob);

            return new GuiaResponse
            {
                NumeroGuiaGerado = numeroGuiaGerado?.FirstOrDefault()?.GuiaId.ToString(),
                StatusGuia = "valida"
            };
        }

        private static string MoneySanitize(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "0";
            return raw.Replace("R$", "").Trim().Replace(".", "").Replace(",", ".");
        }

        private static decimal MoneyToDecimal(string? raw)
        {
            var s = MoneySanitize(raw);
            return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;
        }

    }
}
