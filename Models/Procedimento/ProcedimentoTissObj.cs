using System.Xml.Serialization;
using AtendimentoSemPapel.Models.Guia; 

namespace AtendimentoSemPapel.WebApi.Models.Procedimento
{
    public class ProcedimentoTissObj
    {
        public string hourStart { get; set; } = "00:00";
        public string hourStop { get; set; } = "00:00";
        public string tableNumber { get; set; } = "00";
        public string dateExecution { get; set; } = "";
        public string procedureNumber { get; set; } = "";
        public int procedureAmount { get; set; } = 1;
        public string? procedureDescription { get; set; }
        public string reductionAccretion { get; set; } = "0";
        public string priceUnit { get; set; } = "0";
        public string priceTotal { get; set; } = "0";

        // ODONTO
        public string? guideTooth { get; set; }
        public string? guideRegion { get; set; }
        public string? guideFaces { get; set; }

        // HONORÁRIOS
        public string? sequentialItem { get; set; }
        public string? technique { get; set; }
        public string? accessRoad { get; set; }

        [XmlArray("procedureMembers")]
        [XmlArrayItem("membroObj")]
        public List<GuiaAtendimentoObj.MembroObj> procedureMembers { get; set; } = new();
    }
}
