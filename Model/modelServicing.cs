using Newtonsoft.Json;

namespace MIS.Model
{
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class modelServicing : modelBase
    {
        [JsonIgnore]
        public bool isRecordExists { get; set; }
        public int TCount { get; set; }

        // Service
        public int ServiceNo { get; set; }
        public int IRIDNo { get; set; }
        public int FSRNo { get; set; }
        public int JobType { get; set; }
        public int ServiceStatus { get; set; }
        public string ServiceJobTypeDescription { get; set; } 
        public string JobTypeStatusDescription { get; set; } 
        public string ServiceStatusDescription { get; set; } 
        public string RequestNo { get; set; } 
        public string ReferenceNo { get; set; } 
        public string IRNo { get; set; } 
        public string IRNo_fsr { get; set; } 
        public string Remarks { get; set; } 
        public string AppVersion { get; set; } 
        public string AppCRC { get; set; } 
        public string ProcessedBy { get; set; } 
        public string ModifiedBy { get; set; }
        public string JobTypeDescription { get; set; }
        public string ProcessedDate { get; set; }
        public string ServiceReqTime { get; set; }
        public string ReqInstallationDate { get; set; }
        public string CreatedTime { get; set; }
        public string ProblemReported { get; set; }
        public string RMInstruction { get; set; }
        public string DispatchDateTime { get; set; }
        public string DispatchTime { get; set; }
        public int TicketStatus { get; set; }
        public int AssistNo { get; set; }
        public int ProblemNo { get; set; }
        public int isProject { get; set; }

        // Service dates
        public string CreatedDate { get; set; } 
        public string RequestDate { get; set; } 
        public string ServiceReqDate { get; set; } 
        public string ScheduleDate { get; set; } 
        public string ServiceCreatedDate { get; set; } 
        public string ServiceCreatedTime { get; set; } 
        public string DispatchDate { get; set; } 

        // Billing / classification
        public string BillingTypeID { get; set; } 
        public string BillingType { get; set; } 
        public int isBillable { get; set; }
        public int SourceID { get; set; }
        public string Source { get; set; } 
        public int CategoryID { get; set; }
        public string Category { get; set; } 
        public int SubCategoryID { get; set; }
        public string SubCategory { get; set; }

        // Client
        public int ClientID { get; set; }
        public string ClientName { get; set; }
        public string ClientEmail { get; set; }
        public string ClientAddress { get; set; }
        public string ClientContactPerson { get; set; }
        public string ClientTelNo { get; set; }
        public string ClientMobile { get; set; }
        public string ClientCode { get; set; }

        // Merchant
        public int MerchantID { get; set; }
        public string MerchantName { get; set; } 
        public string TID { get; set; } 
        public string MID { get; set; } 
        public string Address { get; set; } 
        public string Province { get; set; } 
        public string Region { get; set; } 
        public int RegionID { get; set; }
        public int RegionType { get; set; }

        // Merchant representative on the job order
        public string CustomerName { get; set; } 
        public string CustomerPosition { get; set; } 
        public string CustomerContactNo { get; set; } 
        public string CustomerEmail { get; set; } 

        // Field engineer
        public int FEID { get; set; }
        public string FEName { get; set; } 
        
        [JsonProperty("Position")]
        public string FEPosition { get; set; } 
        
        [JsonProperty("Email")]
        public string FEEmail { get; set; } 

        // Dispatch
        public int DispatchID { get; set; }
        public string Dispatcher { get; set; } 
        public string DispatchBy { get; set; } 
        public string DispatcherEmail { get; set; } 

        // Current SN
        public int TerminalID { get; set; }
        public string TerminalSN { get; set; } 
        public string TerminalType { get; set; } 
        public string TerminalModel { get; set; } 
        public int SIMID { get; set; }
        public string SIMSN { get; set; } 
        public string SIMCarrier { get; set; } 

        // Replacement SN
        public int ReplaceTerminalID { get; set; }
        public string ReplaceTerminalSN { get; set; } 
        public string ReplaceTerminalType { get; set; } 
        public string ReplaceTerminalModel { get; set; } 
        public int ReplaceSIMID { get; set; }
        public string ReplaceSIMSN { get; set; } 
        public string ReplaceSIMCarrier { get; set; } 

        // FSR
        public string FSRDate { get; set; } 
        public string FSRTime { get; set; } 
        public string TimeArrived { get; set; } 
        public string TimeStart { get; set; } 
        public string TimeEnd { get; set; } 
        public string ActionMade { get; set; } 
        public int ReasonID { get; set; }
        public string Reason { get; set; } 
        public string Dependency { get; set; } 
        public string StatusReason { get; set; } 
        public int isDiagnostic { get; set; }
        public string MerchantRepresentative { get; set; } 
        public string MerchantRepresentativePosition { get; set; } 
        public string MerchantRepresentativeEmail { get; set; } 

        // Mobile
        public int MobileID { get; set; }
        public string MobileTerminalID { get; set; } 
        public string MobileVersion { get; set; }

        public int AssignedTerminalID { get; set; }
        public string AssignedTerminalSN { get; set; }
        public int AssignedSIMID { get; set; }
        public string AssignedSIMSN { get; set; }

        // Merchant extra info
        public string City { get; set; }
        public string ContactPerson { get; set; }
        public string TelNo { get; set; }
        public string Mobile { get; set; }
        public string MerchantEmail { get; set; }
        public string PrimaryNum { get; set; }
        public string SecondaryNum { get; set; }
        public string IRDate { get; set; }
        public string InstallationDate { get; set; }
        public string SpecialInstruction { get; set; }
        public string IRRemarks { get; set; }
        public string IRStatusDescription { get; set; }
        public int ZoneID { get; set; }

        // Merchant raw data
        public string ProfileInfo { get; set; }
        public string RawDataInfo { get; set; }
        public string ProfileConfigInfo { get; set; }
    }
}