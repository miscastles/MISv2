using MIS;
using System.Threading;
using static MIS.Function.AppUtilities;

namespace MIS
{
    public class clsResilientAPI
    {
        private clsAPI dbAPI;

        // RAIDEN: DEFAULT VALUES
        public class RetryOptions
        {
            public int MaxAttempts { get; set; } = 3;
            public int DelayMs { get; set; } = 500;
        }
       
        //RAIDEN TODO: MAKE THIS JSON PARAM INSTEAD OF INCREASING AMOUNT OF PARAMETERS TO BE PASSED 
        public bool ExecuteRetryAPI(string APIMethod, string StatementType, string SearchBy, string SearchValue, string MaintenanceType, string SQL, string Action, int pMaxAttempts, int pDelayMs)
        {
            bool fHoldPrompt = clsAPI.SuppressErrorPrompts;

            try
            {
                for (int attempt = 1; attempt <= pMaxAttempts; attempt++)
                {
                    clsGlobalVariables.strException = "";
                    clsAPI.SuppressErrorPrompts = true;

                    dbAPI.ExecuteAPI(APIMethod, StatementType, SearchBy, SearchValue, MaintenanceType, SQL, Action);

                    if (isSuccess() || !isConnectionError() || attempt == pMaxAttempts)
                    {
                        break;
                    }

                    Thread.Sleep(pDelayMs);
                }
            }
            finally
            {
                clsAPI.SuppressErrorPrompts = fHoldPrompt;
            }

            dbAPI.PromptAPIMessage(true, clsGlobalVariables.sAPIResponseCode);
            return isSuccess();
        }

        // RAIDEN: SIMULATE RETURNS
        private static bool isSuccess() => clsGlobalVariables.isAPIResponseOK && clsGlobalVariables.sAPIResponseCode == clsGlobalVariables.SUCCESS_RESPONSE;
        private static bool isConnectionError() => clsGlobalVariables.sAPIResponseCode == clsGlobalVariables.API_RESPONSE_ERROR && (clsGlobalVariables.strException ?? "").Contains("System.Net.WebException");
    }
}