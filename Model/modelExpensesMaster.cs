using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIS.Model
{
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class modelExpensesMaster
    {
        [JsonIgnore]
        public bool isRecordExists { get; set; }
        public int TCount { get; set; }

        public int ExpensesNo { get; set; }
        public string ExpensesType { get; set; }
        
        // detas
        public int ServiceNo { get; set; }
        public int IRIDNo { get; set; }
        public int MerchantID { get; set; }
        public string MerchantName { get; set; }
        public string ServiceDate { get; set; }
        public string ExpensesDate { get; set; }
        public int FEID { get; set; }
        public string FEName { get; set; }
        public int ClientID { get; set; }
        public string ClientName { get; set; }
        public string Location { get; set; }
        public string ReferenceNo { get; set; }
        public string Remarks { get; set; }
        public decimal TotalAmount { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string DateTimeStamp { get; set; }
        public string ServiceNoList { get; set; }
        public string IRIDNoList { get; set; }
        public string IRNoList { get; set; }
        public string ReceiptList { get; set; }
        public string ReceiptDateList { get; set; }
        public string ReceiptAmountList { get; set; }
    }
}
