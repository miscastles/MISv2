using System.Diagnostics;
using System.Threading;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MIS
{
    public class clsResilientAPI
    {
        private clsAPI dbAPI = new clsAPI();
        private clsFunction dbFunction = new clsFunction();

        private int iDelay = 1000; // ms
        bool fNotified = false;

        public bool ExecuteRetryAPI(string APIMethod, string StatementType, string SearchBy, string SearchValue, string MaintenanceType, string SQL, string Action)
        {
            bool fHoldPrompt = clsAPI.SuppressErrorPrompts;
            bool fSuccess = false;
            bool fNoResponse = false;

            int iAttempt = 0;

            Debug.WriteLine("--ExecuteRetryAPI--");
            Debug.WriteLine("Method=" + APIMethod + ", Action=" + Action + ", SearchBy=" + SearchBy + ", MaintenanceType=" + MaintenanceType);

            try
            {
                while (true)
                {
                    iAttempt++;

                    clsGlobalVariables.strException = "";
                    clsGlobalVariables.sAPIResponseCode = "";
                    clsGlobalVariables.isAPIResponseOK = false;
                    clsGlobalVariables.strJSONResponse = "";
                    clsAPI.SuppressErrorPrompts = true;

                    Debug.WriteLine("ExecuteRetryAPI, attempt " + iAttempt.ToString() + " [" + Action + "]");

                    dbAPI.ExecuteAPI(APIMethod, StatementType, SearchBy, SearchValue, MaintenanceType, SQL, Action);

                    fSuccess = isSuccess();
                    fNoResponse = isNoResponse();

                    Debug.WriteLine("ExecuteRetryAPI, attempt " + iAttempt.ToString() +
                                    " result: ResponseCode=[" + clsGlobalVariables.sAPIResponseCode + "]" +
                                    ", isSuccess=" + fSuccess.ToString() +
                                    ", isNoResponse=" + fNoResponse.ToString());

                    if (fSuccess || !fNoResponse)
                    {
                        break;
                    }

                    Debug.WriteLine("ExecuteRetryAPI, no response, retrying in " + iDelay.ToString() + " second(s)");

                    Thread.Sleep(iDelay);

                    if (!fNotified)
                    {
                        fNotified = true;

                        dbFunction.SetMessageBox("MIS cannot reach the server right now." + "\n\n" +
                                                 "Click OK and MIS will keep trying until the connection is back." + "\n" +
                                                 "Please do not close MIS while it is retrying.",
                                                 "Connection lost", clsFunction.IconType.iExclamation);
                    }
                }
            }
            finally
            {
                clsAPI.SuppressErrorPrompts = fHoldPrompt;
            }

            Debug.WriteLine("ExecuteRetryAPI, finished [" + Action + "]: success=" + fSuccess.ToString() + ", attempts used=" + iAttempt.ToString());

            dbAPI.PromptAPIMessage(true, clsGlobalVariables.sAPIResponseCode);
            return fSuccess;
        }

        private static bool isSuccess() => clsGlobalVariables.isAPIResponseOK && clsGlobalVariables.sAPIResponseCode == clsGlobalVariables.SUCCESS_RESPONSE;
        private static bool isNoResponse() => clsGlobalVariables.sAPIResponseCode == clsGlobalVariables.API_RESPONSE_ERROR && (clsGlobalVariables.strJSONResponse ?? "").Length == 0;
    }
}