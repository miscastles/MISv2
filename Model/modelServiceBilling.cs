using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIS.Model
{
    public class modelServiceBilling : modelBase
    {
        // BILLING TYPE
        public List<BillingType> BillingTypes { get; set; } = new List<BillingType>();

        public class BillingType
        {
            public int ID { get; set; }
            public string Description { get; set; }
        }

        // RAIDEN BILLING DETAILS
        public class BillingDetails
        {
            public int bBillingType { get; set; }

            public string bReferenceNo { get; set; }
            public string bStartDate { get; set; }
            public string bEndDate { get; set; }
     
            public string bDescription { get; set; }
            public int bDiscount { get; set; }
        }

        public class BillingReport
        {
            public int TypeID { get; set; }
            public string SummarySearchBy { get; set; }
            public string InvoiceSearchBy { get; set; }
            public int ReportID { get; set; }
        }

        public List<BillingReport> BillingReports { get; } = new List<BillingReport>
        {
            new BillingReport { TypeID = 1, SummarySearchBy = "Leasing-Summary",   InvoiceSearchBy = "Leasing-Invoice",   ReportID = 1002 },
            new BillingReport { TypeID = 2, SummarySearchBy = "Service-Summary",   InvoiceSearchBy = "Service-Invoice",   ReportID = 1001 },
            new BillingReport { TypeID = 3, SummarySearchBy = "TLE-Summary",       InvoiceSearchBy = "TLE-Invoice",       ReportID = 1003 },
            new BillingReport { TypeID = 4, SummarySearchBy = "Warehouse-Summary", InvoiceSearchBy = "Warehouse-Invoice", ReportID = 1005 }
        };
    }
}
