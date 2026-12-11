using Newtonsoft.Json;

namespace MIS.Model
{
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class modelServicingSN : modelBase
    {
        [JsonIgnore]
        public bool isRecordExists { get; set; }

        public int ServiceNo { get; set; }

        // Current terminal
        public int CurTerminalID { get; set; }
        public string CurTerminalSN { get; set; }
        public string CurTerminalCode { get; set; }
        public string CurTerminalType { get; set; }
        public string CurTerminalModel { get; set; }
        public string CurTerminalBrand { get; set; }
        public string CurTerminalLocation { get; set; }
        public string CurTerminalAssetType { get; set; }
        public int CurTerminalStatus { get; set; }
        public string CurTerminalStatusDesc { get; set; }

        // Current SIM
        public int CurSIMID { get; set; }
        public string CurSIMSN { get; set; }
        public string CurSIMCarrier { get; set; }
        public string CurSIMLocation { get; set; }
        public int CurSIMStatus { get; set; }
        public string CurSIMStatusDesc { get; set; }

        // Replacement terminal
        public int RepTerminalID { get; set; }
        public string RepTerminalSN { get; set; }
        public string RepTerminalCode { get; set; }
        public string RepTerminalType { get; set; }
        public string RepTerminalModel { get; set; }
        public string RepTerminalBrand { get; set; }
        public string RepTerminalLocation { get; set; }
        public string RepTerminalAssetType { get; set; }
        public int RepTerminalStatus { get; set; }
        public string RepTerminalStatusDesc { get; set; }

        // Replacement SIM
        public int RepSIMID { get; set; }
        public string RepSIMSN { get; set; }
        public string RepSIMCarrier { get; set; }
        public string RepSIMLocation { get; set; }
        public int RepSIMStatus { get; set; }
        public string RepSIMStatusDesc { get; set; }
    }
}