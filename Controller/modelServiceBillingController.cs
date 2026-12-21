using MIS.AppActivity;
using MIS.AppMainActivity;
using MIS.Model;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using static MIS.Function.AppUtilities;

namespace MIS.Controller
{
    public class modelServiceBillingController
    {
        private static readonly clsAPI dbAPI = new clsAPI();

        public void GenerateInvoice(int pBillingTypeID, string pSearchValue, string pRefNo, string pTerms, string pRefDate, string pDueDate)
        {
            int pReportID = 0;

            switch (pBillingTypeID)
            {
                case 1: pReportID = 1002; break;
                case 2: pReportID = 1001; break;
                case 3: pReportID = 1003; break;
                case 4: pReportID = 1005; break;
            }

            if (pReportID == 0)
            {
                return;
            }

            // Printed on the invoice by AppReports.setReferenceInfo
            BillingActivity.RefNo = pRefNo;
            BillingActivity.RefTerms = pTerms;
            BillingActivity.RefDate = pRefDate;
            BillingActivity.DueDate = pDueDate;

            clsSearch.ClassSearchValue = pSearchValue;

            AppReports.ReportPreview(pReportID);
        }

        public List<modelServiceBilling.BillingType> GetBillingTypeList()
        {
            List<modelServiceBilling.BillingType> rList = new List<modelServiceBilling.BillingType>();

            dbAPI.ExecuteAPI("GET", "View", "Billing-Type", "", "Advance Detail", "", "ViewAdvanceDetail");
            if (dbAPI.isNoRecordFound())
            {
                return rList;
            }

            for (int i = 0; i < clsArray.ID.Length; i++)
            {
                modelServiceBilling.BillingType rItem = JFunc.Deserialized<modelServiceBilling.BillingType>(clsArray.detail_info[i]);

                if (rItem != null)
                {
                    rList.Add(rItem);
                }
            }

            return rList;
        }

        public async Task<DataTable> GetBillingSummary(string pSummarySearchBy, string pSearchValue)
        {
            return await GetReportTable(pSummarySearchBy, pSearchValue);
        }

        public async Task<DataTable> GetBillingHistory(int pBillingTypeID)
        {
            return await GetReportTable("Billing_History", pBillingTypeID.ToString());
        }

        private async Task<DataTable> GetReportTable(string pSearchBy, string pSearchValue)
        {
            AppReports rReport = new AppReports
            {
                StatementType = "View",
                SearchBy = pSearchBy,
                SearchValue = pSearchValue,
                Sql = ""
            };

            DataTable rTable = await rReport.GetsDetails();

            if (rTable == null)
            {
                return new DataTable();
            }

            return rTable;
        }
    }
}