using MIS;
using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using static MIS.Function.AppUtilities;

namespace MIS
{
    public class clsResilientAPI
    {
        private clsAPI dbAPI = new clsAPI();

        // Seconds
        private int iSecondRetry = 1;

        // Limit
        private int iLimitServerFail = 3;

        public bool ExecuteRetryAPI(string APIMethod, string StatementType, string SearchBy, string SearchValue, string MaintenanceType, string SQL, string Action)
        {
            bool fHoldPrompt = clsAPI.SuppressErrorPrompts;
            bool fSuccess = false;
            bool fNoResponse = false;

            int iAttempt = 0;
            int iCountServerFail = 0;

            Debug.WriteLine("--ExecuteRetryAPI--");
            Debug.WriteLine("Method=" + APIMethod + ", Action=" + Action + ", SearchBy=" + SearchBy + ", MaintenanceType=" + MaintenanceType);

            try
            {
                while (true)
                {
                    iAttempt++;

                    // Clear the last result so an old one is never mistaken for this attempt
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

                    if (fSuccess)
                    {
                        break;
                    }

                    if (!fNoResponse)
                    {
                        break;
                    }

                    if (isServerReachable())
                    {
                        iCountServerFail++;

                        Debug.WriteLine("ExecuteRetryAPI, server is reachable but gave no answer, " + iCountServerFail.ToString() + " of " + iLimitServerFail.ToString());

                        if (iCountServerFail >= iLimitServerFail)
                        {
                            break;
                        }
                    }
                    else
                    {
                        iCountServerFail = 0;
                    }

                    Debug.WriteLine("ExecuteRetryAPI, retrying in " + iSecondRetry.ToString() + " second(s)");

                    Thread.Sleep(iSecondRetry * 1000);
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

        private bool isServerReachable()
        {
            bool fReachable = false;

            try
            {
                clsInternet dbInternet = new clsInternet();

                if (dbInternet.CheckServerSocket())
                {
                    fReachable = true;
                }
                else
                {
                    fReachable = false;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("clsResilientAPI.isServerReachable, error=" + ex.Message);
                fReachable = false;
            }

            return fReachable;
        }
    }
}