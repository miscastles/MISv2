using MIS.Model;
using System.Collections.Generic;
using static MIS.Function.AppUtilities;

namespace MIS.Controller
{
    internal class modelExpensesController
    {
        private static readonly clsAPI dbAPI = new clsAPI();

        public modelExpensesMaster GetMasterInfo(int pExpensesNo)
        {
            if (pExpensesNo <= 0)
            {
                return new modelExpensesMaster();
            }

            string rJson = dbAPI.getInfoDetailJSON("Search", "Expenses Master", pExpensesNo.ToString());

            modelExpensesMaster rMaster = JFunc.Deserialized<modelExpensesMaster>(rJson);

            if (rMaster == null)
            {
                return new modelExpensesMaster();
            }

            rMaster.isRecordExists = true;
            rMaster.ExpensesNo = pExpensesNo;

            return rMaster;
        }

        public List<modelExpensesMaster> GetMasterList(string pSearchValue)
        {
            List<modelExpensesMaster> rList = new List<modelExpensesMaster>();

            dbAPI.ExecuteAPI("GET", "View", "Expenses Transaction Master", pSearchValue, "Advance Detail", "", "ViewAdvanceDetail");
            if (dbAPI.isNoRecordFound())
            {
                return rList;
            }

            for (int i = 0; i < clsArray.ID.Length; i++)
            {
                modelExpensesMaster rItem = JFunc.Deserialized<modelExpensesMaster>(clsArray.detail_info[i]);

                if (rItem != null)
                {
                    rList.Add(rItem);
                }
            }

            return rList;
        }

        public List<modelExpensesDetail> GetDetailList(string pExpenseReferenceNo)
        {
            List<modelExpensesDetail> rList = new List<modelExpensesDetail>();

            dbAPI.ExecuteAPI("GET", "View", "Expense Reference List", pExpenseReferenceNo, "Advance Detail", "", "ViewAdvanceDetail");
            if (dbAPI.isNoRecordFound())
            {
                return rList;
            }

            for (int i = 0; i < clsArray.ID.Length; i++)
            {
                modelExpensesDetail rItem = JFunc.Deserialized<modelExpensesDetail>(clsArray.detail_info[i]);

                if (rItem != null)
                {
                    rList.Add(rItem);
                }
            }

            return rList;
        }
    }
}