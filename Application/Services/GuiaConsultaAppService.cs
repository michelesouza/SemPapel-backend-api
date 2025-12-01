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
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace AtendimentoSemPapel.WebApi.Application.Services
{
    public class GuiaConsultaAppService : IGuiaConsultaAppService
    {
        private readonly IGuiaAtendimentoRepository _guia;
        private readonly ITransformarGuiaTiss _transformar;
        private readonly ITokenRepository _token;


        public GuiaConsultaAppService(
            IGuiaAtendimentoRepository guia,
            ITransformarGuiaTiss transformar,
            ITokenRepository token)
        {
            _guia = guia;
            _transformar = transformar;
            _token = token;
        }

        public async Task<GuiaResponse> ProcessarGuiaAsync(GerarAtedimentoRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Token))
                throw new ValidationException("Token é obrigatório.");

            var tokenValido = await _token.ConferirToken(request.Beneficiario.CdTitulo, request.Token);
            if (tokenValido.Count <= 0)
                throw new ValidationException("TOKEN INVÁLIDO.");

            var (beneficiario, medico, procedimento, prestador) = await ValidarDadosGuiaAsync(request);
            var ob = await MontarGuia(beneficiario, medico, procedimento, prestador, 0, request.Token);
            var xml = GerarXmlTissConsulta(ob);
            request.Xml = xml.ToString(SaveOptions.DisableFormatting);

            var numeroGuiaGerado = await _guia.PostGuiaAsync(request);

            if (numeroGuiaGerado == null)
                throw new ValidationException("Erro ao gerar número de guia. Verifique os dados informados.");

            ob.guideNumber = numeroGuiaGerado.FirstOrDefault().GuiaNumero;
            ob.guideId = Convert.ToInt16(numeroGuiaGerado.FirstOrDefault().GuiaId);
            
            ob.guideXML = GerarXmlTissConsulta(ob).ToString();
            await _guia.AlterarXml(ob);


            return new GuiaResponse
            {
                NumeroGuiaGerado = numeroGuiaGerado?.FirstOrDefault()?.GuiaId.ToString(),
                StatusGuia = "valida"
            };
        }




        public async Task<GuiaResponse> ProcessarGuiaImpressaoAsync(GerarAtedimentoRequest request)
        {
            request.Token = string.Empty;
            var (beneficiario, medico, procedimento, prestador) = await ValidarDadosGuiaAsync(request);
            var guiaObj = await MontarGuia(beneficiario, medico, procedimento, prestador, 0, request.Token);
            var xml = GerarXmlTissConsulta(guiaObj);
            request.Xml = xml.ToString(SaveOptions.DisableFormatting);

            var numeroGuiaGerado = await _guia.PostGuiaAsync(request);
            if (numeroGuiaGerado == null)
                throw new ValidationException("Erro ao gerar número de guia. Verifique os dados informados.");

            var guia = numeroGuiaGerado.First();
            guiaObj.guideNumber = guia.GuiaNumero;
            guiaObj.guideId = Convert.ToInt32(guia.GuiaId);
            guiaObj.guideXML = xml.ToString();
            await _guia.AlterarXml(guiaObj);

            return new GuiaResponse
            {
                NumeroGuiaGerado = guia.GuiaId.ToString(),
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


        private async Task<GuiaAtendimentoObj> MontarGuia(BeneficiarioModel beneficiario,
            MedicosModel medico, ProcedimentoModel procedimento,
            PrestadorModels prestador, int numeroGuia,
            string token)
        {
            var random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var codigo = new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
            var dataHoraToken = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            var uf = (int)Enum.Parse<UF>(medico.Uf);
            return new GuiaAtendimentoObj
            {
                lotId = 0,
                providerId = "",
                guideOrgimId = 1,
                providerLoginId = 0,
                guideId = numeroGuia,
                guideTypeId = 4,
                guideStatusId = 3,
                guideProcedureOk = 1,
                guideBatchClosure = 0,
                guideCheckingStatus = 2,
                guideXML = "",
                guideANS = "359661",
                guideToken = token,
                guideNumber = numeroGuia.ToString(),
                guideNumberHealth = "",
                guideDayCare = DateTime.Now.ToString("yyyy-MM-dd"),
                guideBeneficiaryRN = "N",
                guideBeneficiaryName = beneficiario.ds_pessoa,
                guideBeneficiaryNumber = beneficiario.cd_titulo,
                guideBeneficiaryNumberCompanion = "0",
                guideBeneficiaryCompanionRG = "",
                guideBeneficiaryCompanionName = "",
                guideBeneficiaryCompanionType = "",
                guidePerformerName = prestador.DsFilial,
                guidePerformerCode = prestador.CdPrestador,
                guidePerformerCNES = prestador.CdCnes,
                guidePerformerCodeType = "codigoPrestadorNaOperadora",
                guidePerformerProfName = medico.Nome,
                guidePerformerProfCode = medico.Cpf,
                guidePerformerProfAdviceUF = uf.ToString(),
                guidePerformerProfAdviceCBOS = "999999",
                guidePerformerProfAdviceNumber = medico.Crm,
                guidePerformerProfAdviceAcronym = "6",
                guideQueryType = "1",
                guideIndicationCrahs = "9",
                guideObservation = string.IsNullOrEmpty(token)
                ? "Guia gerada no Atendimento sem papel sem a validação do associado."
                : $"Guia Gerado no Atendimento sem papel, token={token} - {dataHoraToken} e o código gerado foi {codigo}",
                guideTableNumber = "00",
                guideProcedureNumber = procedimento.cd_externo,
                guidePriceProcedure = 0,
                guidePriceDaily = 0,
                guidePriceRatesRents = 0,
                guidePriceMaterials = 0,
                guidePriceMedicines = 0,
                guidePriceOPME = 0,
                guidePriceMedicinalGases = 0,
                guidePriceGrandTotal = Convert.ToString(0),
                guideBlocked = false,
                guidePerformerProfRede = true,
                guideBeneficiaryToken = token.ToString(),
                guideDelete = false
            };
        }

        public static XElement GerarXmlTissConsulta(GuiaAtendimentoObj guia)
        {

            var xml = new XElement("guiaAtendimentoObj",
                new XAttribute(XNamespace.Xmlns + "xsd", XNamespace.Get("http://www.w3.org/2001/XMLSchema")),
                new XAttribute(XNamespace.Xmlns + "xsi", XNamespace.Get("http://www.w3.org/2001/XMLSchema-instance")),
                new XElement("lotId", guia.lotId),
                new XElement("providerId", guia.providerId),
                new XElement("guideOrgimId", guia.guideOrgimId),
                new XElement("providerLoginId", guia.providerLoginId),
                new XElement("guideId", guia.guideId),
                new XElement("guideTypeId", guia.guideTypeId),
                new XElement("guideStatusId", guia.guideStatusId),
                new XElement("guideProcedureOk", guia.guideProcedureOk),
                new XElement("guideBatchClosure", guia.guideBatchClosure),
                new XElement("guideCheckingStatus", guia.guideCheckingStatus),
                new XElement("guideANS", guia.guideANS),
                new XElement("guideToken", guia.guideToken ?? string.Empty),
                new XElement("guideNumber", guia.guideNumber),
                new XElement("guideNumberHealth", guia.guideNumberHealth ?? string.Empty),
                new XElement("guideDayCare", guia.guideDayCare),
                new XElement("guideBeneficiaryRN", guia.guideBeneficiaryRN),
                new XElement("guideBeneficiaryName", guia.guideBeneficiaryName),
                new XElement("guideBeneficiaryNumber", guia.guideBeneficiaryNumber),
                new XElement("guideBeneficiaryNumberCompanion", guia.guideBeneficiaryNumberCompanion ?? "0"),
                new XElement("guideBeneficiaryCompanionRG", guia.guideBeneficiaryCompanionRG ?? string.Empty),
                new XElement("guideBeneficiaryCompanionName", guia.guideBeneficiaryCompanionName ?? string.Empty),
                new XElement("guideBeneficiaryCompanionType", guia.guideBeneficiaryCompanionType ?? string.Empty),
                new XElement("guidePerformerName", guia.guidePerformerName),
                new XElement("guidePerformerCode", guia.guidePerformerCode),
                new XElement("guidePerformerCNES", guia.guidePerformerCNES),
                new XElement("guidePerformerCodeType", guia.guidePerformerCodeType),
                new XElement("guidePerformerProfName", guia.guidePerformerProfName),
                new XElement("guidePerformerProfCode", guia.guidePerformerProfCode),
                new XElement("guidePerformerProfAdviceUF", guia.guidePerformerProfAdviceUF),
                new XElement("guidePerformerProfAdviceCBOS", guia.guidePerformerProfAdviceCBOS),
                new XElement("guidePerformerProfAdviceNumber", guia.guidePerformerProfAdviceNumber),
                new XElement("guidePerformerProfAdviceAcronym", guia.guidePerformerProfAdviceAcronym),
                new XElement("guideQueryType", guia.guideQueryType),
                new XElement("guideIndicationCrahs", guia.guideIndicationCrahs),
                new XElement("guideObservation", guia.guideObservation),
                new XElement("guideTableNumber", guia.guideTableNumber),
                new XElement("guideProcedureNumber", guia.guideProcedureNumber),
                // Procedimentos
                new XElement("guidePriceProcedure", guia.guidePriceProcedure),
                new XElement("guidePriceDaily", guia.guidePriceDaily),
                new XElement("guidePriceRatesRents", guia.guidePriceRatesRents),
                new XElement("guidePriceMaterials", guia.guidePriceMaterials),
                new XElement("guidePriceMedicines", guia.guidePriceMedicines),
                new XElement("guidePriceOPME", guia.guidePriceOPME),
                new XElement("guidePriceMedicinalGases", guia.guidePriceMedicinalGases),
                new XElement("guidePriceGrandTotal", guia.guidePriceGrandTotal.Replace(",", ".")),
                new XElement("guideBlocked", guia.guideBlocked.ToString().ToLower()),
                new XElement("guidePerformerProfRede", guia.guidePerformerProfRede.ToString().ToLower()),
                new XElement("guideBeneficiaryToken", guia.guideBeneficiaryToken ?? string.Empty),
                new XElement("guideDelete", guia.guideDelete.ToString().ToLower())
            );

            return xml;
        }

    }
}
