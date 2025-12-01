using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using AtendimentoSemPapel.Models.Guia;
using AtendimentoSemPapel.WebApi.Models.Atendimeto;
using AtendimentoSemPapel.WebApi.Models.Procedimento;
using Newtonsoft.Json.Linq;

namespace AtendimentoSemPapel.WebApi.Services.Tiss
{
    public static class TissXmlGenerator
    {       
        public static GuiaAtendimentoObj DeserealizarXmlGuia(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml))
                return null;

            try
            {
                var serializer = new XmlSerializer(typeof(GuiaAtendimentoObj));


                var emptyNamespaces = new XmlSerializerNamespaces();
                emptyNamespaces.Add("", "");

                using var stringReader = new StringReader(xml.Trim());

                var settings = new XmlReaderSettings { IgnoreWhitespace = true };
                using var reader = XmlReader.Create(stringReader, settings);

                return (GuiaAtendimentoObj)serializer.Deserialize(reader);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro na desserialização: " + ex.Message);
                throw;
            }
        }

        public static class XmlHelper
        {
            public static T DeserializeXml<T>(string xml)
            {
                using var reader = new StringReader(xml);
                var serializer = new XmlSerializer(typeof(T));
                return (T)serializer.Deserialize(reader);
            }
        }

        public static class LoteGuiasXmlBuilder
        {
            public static XDocument GerarXmlEnvioLote(List<XElement> guiasXml, string numeroLote, string codigoPrestador, string ansRegistro)
            {
                XNamespace soapenv = "http://schemas.xmlsoap.org/soap/envelope/";
                XNamespace tiss = "http://www.ans.gov.br/padroes/tiss/schemas";
                XNamespace xd = "http://www.w3.org/2000/09/xmldsig#";

                return new XDocument(
                    new XDeclaration("1.0", "utf-8", null),
                    new XElement(soapenv + "Envelope",
                        new XAttribute(XNamespace.Xmlns + "soapenv", soapenv),
                        new XAttribute(XNamespace.Xmlns + "xd", xd),
                        new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                        new XAttribute(XNamespace.Xmlns + "xsd", "http://www.w3.org/2001/XMLSchema"),
                        new XElement(soapenv + "Header"),
                        new XElement(soapenv + "Body",
                            new XElement(tiss + "loteGuiasWS",
                                new XElement(tiss + "cabecalho",
                                    new XElement(tiss + "identificacaoTransacao",
                                        new XElement(tiss + "tipoTransacao", "ENVIO_LOTE_GUIAS"),
                                        new XElement(tiss + "sequencialTransacao", numeroLote),
                                        new XElement(tiss + "dataRegistroTransacao", DateTime.Now.ToString("yyyy-MM-dd")),
                                        new XElement(tiss + "horaRegistroTransacao", DateTime.Now.ToString("HH:mm:ss.fffffffzzz"))
                                    ),
                                    new XElement(tiss + "origem",
                                        new XElement(tiss + "identificacaoPrestador",
                                            new XElement(tiss + "codigoPrestadorNaOperadora", codigoPrestador)
                                        )
                                    ),
                                    new XElement(tiss + "destino",
                                        new XElement(tiss + "registroANS", ansRegistro)
                                    ),
                                    new XElement(tiss + "versaoPadrao", "3.02.00")
                                ),
                                new XElement(tiss + "hash"),
                                new XElement(tiss + "loteGuias",
                                    new XElement(tiss + "numeroLote", numeroLote),
                                    new XElement(tiss + "guiasTISS", guiasXml)
                                )
                            )
                        )
                    )
                );
            }
        }
                      
        public static XElement ConverterParaGuiaConsulta(GuiaAtendimentoObj guia)
        {
            XNamespace ns = "http://www.ans.gov.br/padroes/tiss/schemas";

            return new XElement(ns + "guiaConsulta",
                new XElement(ns + "cabecalhoConsulta",
                    new XElement(ns + "registroANS", guia.guideANS),
                    new XElement(ns + "numeroGuiaPrestador", guia.guideId)
                ),
                new XElement(ns + "dadosBeneficiario",
                    new XElement(ns + "numeroCarteira", guia.guideBeneficiaryNumber),
                    new XElement(ns + "atendimentoRN", guia.guideBeneficiaryRN),
                    new XElement(ns + "nomeBeneficiario", guia.guideBeneficiaryName)
                ),
                new XElement(ns + "contratadoExecutante",
                    new XElement(ns + "codigoPrestadorNaOperadora", guia.guidePerformerCode),
                    new XElement(ns + "nomeContratado", guia.guidePerformerName),
                    new XElement(ns + "CNES", guia.guidePerformerCNES)
                ),
                new XElement(ns + "profissionalExecutante",
                    new XElement(ns + "conselhoProfissional", guia.guidePerformerProfAdviceAcronym),
                    new XElement(ns + "numeroConselhoProfissional", guia.guidePerformerProfAdviceNumber),
                    new XElement(ns + "UF", guia.guidePerformerProfAdviceUF),
                    new XElement(ns + "CBOS", guia.guidePerformerProfAdviceCBOS)
                ),
                new XElement(ns + "indicacaoAcidente", guia.guideIndicationCrahs),
                new XElement(ns + "dadosAtendimento",
                    new XElement(ns + "dataAtendimento", guia.guideDayCare),
                    new XElement(ns + "tipoConsulta", guia.guideQueryType),
                    new XElement(ns + "procedimento",
                        new XElement(ns + "codigoTabela", guia.guideTableNumber),
                        new XElement(ns + "codigoProcedimento", "10101012"),
                        new XElement(ns + "valorProcedimento", guia.guidePriceGrandTotal)
                    )
                )
            );
        }

        public static XElement ConverterParaGuiaSPADT(GuiaAtendimentoObj guia)
        {
            XNamespace ns = "http://www.ans.gov.br/padroes/tiss/schemas";
            var ptBR = new CultureInfo("pt-BR");


            decimal valorProcedimentos = (guia.guideProcedures ?? Enumerable.Empty<ProcedimentoTissObj>())
                .Sum(p =>
                {
                    decimal total = 0m;


                    var sTotal = (p.priceTotal ?? string.Empty)
                                    .Replace("R$", "", StringComparison.OrdinalIgnoreCase)
                                    .Trim();

                    if (!decimal.TryParse(sTotal, NumberStyles.Any, ptBR, out total) &&
                        !decimal.TryParse(sTotal, NumberStyles.Any, CultureInfo.InvariantCulture, out total))
                    {
                        var sUnit = (p.priceUnit ?? string.Empty)
                                        .Replace("R$", "", StringComparison.OrdinalIgnoreCase)
                                        .Trim();

                        decimal unit = 0m;
                        if (!decimal.TryParse(sUnit, NumberStyles.Any, ptBR, out unit))
                            decimal.TryParse(sUnit, NumberStyles.Any, CultureInfo.InvariantCulture, out unit);

                        string sQtd = (p.procedureAmount == null ? "0" : p.procedureAmount.ToString()).Trim();
                        int qtd = 0;
                        int.TryParse(sQtd, out qtd);

                        var sRed = (p.reductionAccretion ?? string.Empty)
                                        .Replace("R$", "", StringComparison.OrdinalIgnoreCase)
                                        .Trim();

                        decimal red = 0m;
                        if (!decimal.TryParse(sRed, NumberStyles.Any, ptBR, out red))
                            decimal.TryParse(sRed, NumberStyles.Any, CultureInfo.InvariantCulture, out red);

                        total = unit * qtd;
                        if (red != 0m)
                            total -= total * red;
                    }

                    return total;
                });

            decimal valorDiarias = guia.guidePriceDaily;
            decimal valorTaxasAlugueis = guia.guidePriceRatesRents;
            decimal valorMateriais = guia.guidePriceMaterials;
            decimal valorMedicamentos = guia.guidePriceMedicines;
            decimal valorOPME = guia.guidePriceOPME;
            decimal valorGasesMedicinais = guia.guidePriceMedicinalGases;

            decimal valorTotalGeral = valorProcedimentos
                                    + valorDiarias
                                    + valorTaxasAlugueis
                                    + valorMateriais
                                    + valorMedicamentos
                                    + valorOPME
                                    + valorGasesMedicinais;

            var guiaSpSadt = new XElement(ns + "guiaSP-SADT",
                new XElement(ns + "cabecalhoGuia",
                    new XElement(ns + "registroANS", guia.guideANS),
                    new XElement(ns + "numeroGuiaPrestador", guia.guideId)
                ),

                new XElement(ns + "dadosBeneficiario",
                    new XElement(ns + "numeroCarteira", guia.guideBeneficiaryNumber),
                    new XElement(ns + "atendimentoRN", guia.guideBeneficiaryRN),
                    new XElement(ns + "nomeBeneficiario", guia.guideBeneficiaryName)
                ),

                new XElement(ns + "dadosSolicitante",
                    new XElement(ns + "contratadoSolicitante",
                        new XElement(ns + "codigoPrestadorNaOperadora", guia.guideRequestorCode ?? "00000000"),
                        new XElement(ns + "nomeContratado", guia.guideRequestorName ?? string.Empty)
                    ),
                    new XElement(ns + "profissionalSolicitante",
                        new XElement(ns + "conselhoProfissional", guia.guideRequestorProfAdviceAcronym ?? "6"),
                        new XElement(ns + "numeroConselhoProfissional", guia.guideRequestorProfAdviceNumber),
                        new XElement(ns + "UF", guia.guideRequestorProfAdviceUF),
                        new XElement(ns + "CBOS", guia.guideRequestorProfAdviceCBOS)
                    )
                ),

                new XElement(ns + "dadosSolicitacao",
                    new XElement(ns + "caraterAtendimento", guia.guideRequestorCharaterService) 
                ),

                new XElement(ns + "dadosExecutante",
                    new XElement(ns + "contratadoExecutante",
                        new XElement(ns + "codigoPrestadorNaOperadora", guia.guidePerformerCode),
                        new XElement(ns + "nomeContratado", guia.guidePerformerName)
                    ),
                    new XElement(ns + "CNES", guia.guidePerformerCNES)
                ),

                new XElement(ns + "dadosAtendimento",
                    new XElement(ns + "tipoAtendimento", guia.guideServiceType),  
                    new XElement(ns + "indicacaoAcidente", guia.guideIndicationCrahs)
                ),

                new XElement(ns + "procedimentosExecutados",
                    (guia.guideProcedures ?? Enumerable.Empty<ProcedimentoTissObj>())
                        .Select(p => new XElement(ns + "procedimentoExecutado",
                            new XElement(ns + "dataExecucao",
                                DateTime.TryParse(p.dateExecution, out var dtExec)
                                    ? dtExec.ToString("yyyy-MM-dd")
                                    : string.Empty
                            ),
                            new XElement(ns + "horaInicial",
                                DateTime.TryParse(p.hourStart, out var hrIni)
                                    ? hrIni.ToString("HH:mm:ss.0000000K", CultureInfo.InvariantCulture)
                                    : string.Empty
                            ),
                            new XElement(ns + "horaFinal",
                                DateTime.TryParse(p.hourStop, out var hrFim)
                                    ? hrFim.ToString("HH:mm:ss.0000000K", CultureInfo.InvariantCulture)
                                    : string.Empty
                            ),

                            new XElement(ns + "procedimento",
                                new XElement(ns + "codigoTabela", p.tableNumber),
                                new XElement(ns + "codigoProcedimento", p.procedureNumber),
                                new XElement(ns + "descricaoProcedimento", p.procedureDescription ?? string.Empty)
                            ),
                            new XElement(ns + "quantidadeExecutada", p.procedureAmount),
                            new XElement(ns + "reducaoAcrescimo", p.reductionAccretion),
                            new XElement(ns + "valorUnitario", p.priceUnit),
                            new XElement(ns + "valorTotal", p.priceTotal)
                        ))
                ),

                new XElement(ns + "observacao", guia.guideObservation ?? string.Empty),

                new XElement(ns + "valorTotal",
                    new XElement(ns + "valorProcedimentos", valorProcedimentos.ToString("0.##", CultureInfo.InvariantCulture)),
                    new XElement(ns + "valorDiarias", valorDiarias.ToString("0.##", CultureInfo.InvariantCulture)),
                    new XElement(ns + "valorTaxasAlugueis", valorTaxasAlugueis.ToString("0.##", CultureInfo.InvariantCulture)),
                    new XElement(ns + "valorMateriais", valorMateriais.ToString("0.##", CultureInfo.InvariantCulture)),
                    new XElement(ns + "valorMedicamentos", valorMedicamentos.ToString("0.##", CultureInfo.InvariantCulture)),
                    new XElement(ns + "valorOPME", valorOPME.ToString("0.##", CultureInfo.InvariantCulture)),
                    new XElement(ns + "valorGasesMedicinais", valorGasesMedicinais.ToString("0.##", CultureInfo.InvariantCulture)),
                    new XElement(ns + "valorTotalGeral", valorTotalGeral.ToString("0.##", CultureInfo.InvariantCulture))
                )
            );

            return guiaSpSadt;
        }

        public static XElement ConverterParaGuiaHonorarios(GuiaAtendimentoObj guia)
        {
            XNamespace soapenv = "http://schemas.xmlsoap.org/soap/envelope/";
            XNamespace sch = "http://www.ans.gov.br/padroes/tiss/schemas";
            XNamespace xd = "http://www.w3.org/2000/09/xmldsig#";

            var dataHoje = DateTime.Now.ToString("yyyy-MM-dd");
            var horaAgora = DateTime.Now.ToString("HH:mm:ss");

            var envelope = new XElement(soapenv + "Envelope",
                new XAttribute(XNamespace.Xmlns + "soapenv", soapenv),
                new XAttribute(XNamespace.Xmlns + "sch", sch),
                new XAttribute(XNamespace.Xmlns + "xd", xd),

                new XElement(soapenv + "Header"),
                new XElement(soapenv + "Body",
                    new XElement(sch + "loteGuiasWS",
                        new XAttribute(XNamespace.Xmlns + "ds", "http://www.w3.org/2000/09/xmldsig#"),
                        new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                        new XAttribute(XNamespace.Xmlns + "xsd", "http://www.w3.org/2001/XMLSchema"),
                        new XAttribute(XNamespace.Xmlns + "sch", sch),
                        new XAttribute(XNamespace.Xmlns + "xd", xd),

                        new XElement(sch + "cabecalho",
                            new XElement(sch + "identificacaoTransacao",
                                new XElement(sch + "tipoTransacao", "ENVIO_LOTE_GUIAS"),
                                new XElement(sch + "sequencialTransacao", guia.guideNumber ?? "00000001"),
                                new XElement(sch + "dataRegistroTransacao", dataHoje),
                                new XElement(sch + "horaRegistroTransacao", horaAgora)
                            ),
                            new XElement(sch + "origem",
                                new XElement(sch + "identificacaoPrestador",
                                    new XElement(sch + "codigoPrestadorNaOperadora", guia.guidePerformerCode ?? "00000000")
                                )
                            ),
                            new XElement(sch + "destino",
                                new XElement(sch + "registroANS", guia.guideANS ?? "000000")
                            ),
                            new XElement(sch + "versaoPadrao", "3.02.00")
                        ),

                        new XElement(sch + "loteGuias",
                            new XElement(sch + "numeroLote", guia.guideNumber ?? "00000001"),

                            new XElement(sch + "guiasTISS",
                                new XElement(sch + "guiaHonorarios",

                                    new XElement(sch + "cabecalhoGuia",
                                        new XElement(sch + "registroANS", guia.guideANS ?? string.Empty),
                                        new XElement(sch + "numeroGuiaPrestador", guia.guideNumber ?? string.Empty)
                                    ),

                                    new XElement(sch + "guiaSolicInternacao", guia.guideNumberPrincipal ?? string.Empty),

                                    new XElement(sch + "beneficiario",
                                        new XElement(sch + "numeroCarteira", guia.guideBeneficiaryNumber ?? string.Empty),
                                        new XElement(sch + "nomeBeneficiario", guia.guideBeneficiaryName ?? string.Empty),
                                        new XElement(sch + "atendimentoRN", guia.guideBeneficiaryRN ?? "N")
                                    ),

                                    new XElement(sch + "localContratado",
                                        new XElement(sch + "codigoContratado",
                                            new XElement(sch + "codigoNaOperadora", guia.guideLocalContractorCode ?? string.Empty)
                                        ),
                                        new XElement(sch + "nomeContratado", guia.guideLocalContractorName ?? string.Empty),
                                        new XElement(sch + "cnes", guia.guideLocalContractorCNES ?? string.Empty)
                                    ),

                                    new XElement(sch + "dadosContratadoExecutante",
                                        new XElement(sch + "codigonaOperadora", guia.guidePerformerCode ?? string.Empty),
                                        new XElement(sch + "nomeContratadoExecutante", guia.guidePerformerName ?? string.Empty),
                                        new XElement(sch + "cnesContratadoExecutante", guia.guidePerformerCNES ?? string.Empty)
                                    ),

                                    new XElement(sch + "dadosInternacao",
                                        new XElement(sch + "dataInicioFaturamento", guia.guideDateStartBilling ?? dataHoje),
                                        new XElement(sch + "dataFimFaturamento", guia.guideDateStopBilling ?? dataHoje)
                                    ),

                                    new XElement(sch + "procedimentosRealizados",
                                        (guia.guideProcedures ?? Enumerable.Empty<ProcedimentoTissObj>()).Select(p =>
                                            new XElement(sch + "procedimentoRealizado",
                                                new XElement(sch + "dataExecucao",
                                                    DateTime.TryParse(p.dateExecution, out var dt)
                                                        ? dt.ToString("yyyy-MM-dd")
                                                        : dataHoje),
                                                new XElement(sch + "horaInicial", p.hourStart ?? "00:00:00"),
                                                new XElement(sch + "procedimento",
                                                    new XElement(sch + "codigoTabela", p.tableNumber ?? "22"),
                                                    new XElement(sch + "codigoProcedimento", p.procedureNumber ?? string.Empty),
                                                    new XElement(sch + "descricaoProcedimento", p.procedureDescription ?? string.Empty)
                                                ),
                                                new XElement(sch + "quantidadeExecutada", p.procedureAmount),
                                                new XElement(sch + "viaAcesso", p.accessRoad ?? "1"),
                                                new XElement(sch + "tecnicaUtilizada", p.technique ?? "1"),
                                                new XElement(sch + "reducaoAcrescimo", p.reductionAccretion?.Replace(",", ".") ?? "0"),
                                                new XElement(sch + "valorUnitario", p.priceUnit?.Replace(",", ".") ?? "0"),
                                                new XElement(sch + "valorTotal", p.priceTotal?.Replace(",", ".") ?? "0"),

                                                new XElement(sch + "profissionais",
                                                    (guia.procedureMembers ?? Enumerable.Empty<GuiaAtendimentoObj.MembroObj>())
                                                        .Select(m =>
                                                            new XElement(sch + "profissionais",
                                                                new XElement(sch + "grauParticipacao", m.memberDegree ?? "00"),
                                                                new XElement(sch + "codProfissional",
                                                                    new XElement(sch + "codigoPrestadorNaOperadora", m.memberCode ?? string.Empty)
                                                                ),
                                                                new XElement(sch + "nomeProfissional", m.memberName ?? string.Empty),
                                                                new XElement(sch + "conselhoProfissional", m.memberAdviceAcronym ?? "6"),
                                                                new XElement(sch + "numeroConselhoProfissional", m.memberAdviceCode ?? string.Empty),
                                                                new XElement(sch + "UF", m.memberAdviceUF ?? "35"),
                                                                new XElement(sch + "CBO", m.memberCBOS ?? "999999")
                                                            )
                                                        )
                                                )
                                            )
                                        )
                                    ),

                                    new XElement(sch + "valorTotalHonorarios",
                                        guia.guidePriceGrandTotal ?? "0"
                                    ),

                                    new XElement(sch + "dataEmissaoGuia",
                                        guia.guideDateIssuance ?? dataHoje)
                                )
                            ),

                            new XElement(sch + "hash")
                        )
                    )
                )
            );

            return envelope;
        }

        public static XElement GerarXmlTissConsulta(GuiaAtendimentoObj guia)
        {

            var ns = XNamespace.Get("http://www.w3.org/2001/XMLSchema");
            var xsi = XNamespace.Get("http://www.w3.org/2001/XMLSchema-instance");

            var xml = new XElement("guiaAtendimentoObj",
                new XAttribute(XNamespace.Xmlns + "xsd", ns),
                new XAttribute(XNamespace.Xmlns + "xsi", xsi),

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

        public static XElement GerarXmlTissHonorarios(GuiaAtendimentoObj guia)
        {
            var ns = XNamespace.Get("http://www.w3.org/2001/XMLSchema");
            var xsi = XNamespace.Get("http://www.w3.org/2001/XMLSchema-instance");

            var xml = new XElement("guiaAtendimentoObj",
                new XAttribute(XNamespace.Xmlns + "xsd", ns),
                new XAttribute(XNamespace.Xmlns + "xsi", xsi),

                new XElement("lotId", guia.lotId),
                new XElement("lotStatusId", guia.lotStatusId ?? "0"),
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
                new XElement("guideNumber", guia.guideNumber ?? string.Empty),
                new XElement("guideNumberHealth", guia.guideNumberHealth ?? string.Empty),
                new XElement("guideNumberPrincipal", guia.guideNumberPrincipal ?? string.Empty),
                new XElement("guidePassword", guia.guidePassword ?? string.Empty),
                new XElement("guideDateIssuance", guia.guideDateIssuance ?? string.Empty),
                new XElement("guideBeneficiaryRN", guia.guideBeneficiaryRN ?? string.Empty),
                new XElement("guideBeneficiaryName", guia.guideBeneficiaryName ?? string.Empty),
                new XElement("guideBeneficiaryNumber", guia.guideBeneficiaryNumber ?? string.Empty),
                new XElement("guidePerformerName", guia.guidePerformerName ?? string.Empty),
                new XElement("guidePerformerCode", guia.guidePerformerCode ?? string.Empty),
                new XElement("guidePerformerCNES", guia.guidePerformerCNES ?? string.Empty),
                new XElement("guideLocalContractorCode", guia.guideLocalContractorCode ?? string.Empty),
                new XElement("guideLocalContractorCNES", guia.guideLocalContractorCNES ?? string.Empty),
                new XElement("guideLocalContractorName", guia.guideLocalContractorName ?? string.Empty),
                new XElement("guideLocalContractorCodeType", guia.guideLocalContractorCodeType ?? string.Empty),
                new XElement("guideDateStopBilling", guia.guideDateStopBilling ?? string.Empty),
                new XElement("guideDateStartBilling", guia.guideDateStartBilling ?? string.Empty),
                new XElement("guideObservation", guia.guideObservation ?? string.Empty),

                new XElement("guideProcedures",
                    (guia.guideProcedures ?? Enumerable.Empty<ProcedimentoTissObj>())
                        .Select(p =>
                        {
                            string dataExec = p.dateExecution;
                            if (DateTime.TryParse(p.dateExecution, out var dt))
                                dataExec = dt.ToString("dd/MM/yyyy");

                            return new XElement("procedimentosObj",
                                new XElement("sequentialItem", p.sequentialItem ?? "1"),
                                new XElement("hourStart", p.hourStart ?? "00:00"),
                                new XElement("technique", p.technique ?? "1"),
                                new XElement("accessRoad", p.accessRoad ?? "1"),
                                new XElement("tableNumber", p.tableNumber ?? "22"),
                                new XElement("dateExecution", dataExec),
                                new XElement("procedureNumber", p.procedureNumber ?? string.Empty),
                                new XElement("procedureAmount", p.procedureAmount),
                                new XElement("procedureDescription", p.procedureDescription ?? string.Empty),
                                new XElement("reductionAccretion", p.reductionAccretion?.Replace(",", ".") ?? "0"),
                                new XElement("priceUnit", p.priceUnit?.Replace(",", ".") ?? "0"),
                                new XElement("priceTotal", p.priceTotal?.Replace(",", ".") ?? "0"),

                                new XElement("procedureMembers",
                                    (guia.procedureMembers ?? Enumerable.Empty<GuiaAtendimentoObj.MembroObj>())
                                        .Select(m => new XElement("membroObj",
                                            new XElement("memberName", m.memberName),
                                            new XElement("memberCode", m.memberCode),
                                            new XElement("memberDegree", m.memberDegree),
                                            new XElement("memberCodeType", m.memberCodeType),
                                            new XElement("memberCBOS", m.memberCBOS),
                                            new XElement("memberAdviceUF", m.memberAdviceUF),
                                            new XElement("memberAdviceCode", m.memberAdviceCode),
                                            new XElement("memberAdviceAcronym", m.memberAdviceAcronym)
                                        ))
                                )
                            );
                        })
                ),

                new XElement("guidePriceProcedure", guia.guidePriceProcedure.ToString(CultureInfo.InvariantCulture)),
                new XElement("guidePriceDaily", guia.guidePriceDaily),
                new XElement("guidePriceRatesRents", guia.guidePriceRatesRents),
                new XElement("guidePriceMaterials", guia.guidePriceMaterials),
                new XElement("guidePriceMedicines", guia.guidePriceMedicines),
                new XElement("guidePriceOPME", guia.guidePriceOPME),
                new XElement("guidePriceMedicinalGases", guia.guidePriceMedicinalGases),
                new XElement("guidePriceGrandTotal", guia.guidePriceGrandTotal ?? "0"),

                new XElement("guideBlocked", guia.guideBlocked.ToString().ToLowerInvariant()),
                new XElement("guidePerformerProfRede", guia.guidePerformerProfRede.ToString().ToLowerInvariant()),
                new XElement("guideDelete", guia.guideDelete.ToString().ToLowerInvariant()),
                new XElement("guideProcess", guia.guideProcess ?? string.Empty)
            );

            return xml;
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

        public static XElement GerarXmlTissSPADT(GuiaAtendimentoObj guia)
        {
            var ptBR = new CultureInfo("pt-BR");

           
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

           
            var totalDespesas = (guia.guideOtherExpenses ?? Enumerable.Empty<OutrosProcedimentosObj>())
                .Sum(e =>
                {
                    var s = (e.expensesPriceTotal ?? "").Replace("R$", "", StringComparison.OrdinalIgnoreCase).Trim();
                    if (!decimal.TryParse(s, NumberStyles.Any, ptBR, out var v) &&
                        !decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out v))
                        v = 0m;
                    return v;
                });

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
                new XElement("guidePerformerProfName", guia.guidePerformerProfName),
                new XElement("guidePerformerProfCode", guia.guidePerformerProfCode),
                new XElement("guidePerformerProfAdviceUF", guia.guidePerformerProfAdviceUF),
                new XElement("guidePerformerProfAdviceCBOS", guia.guidePerformerProfAdviceCBOS),
                new XElement("guidePerformerProfAdviceNumber", guia.guidePerformerProfAdviceNumber),
                new XElement("guidePerformerProfAdviceAcronym", guia.guidePerformerProfAdviceAcronym),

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
