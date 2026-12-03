using System;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace MIS
{
    public static class clsConnectionMonitor
    {
        private static clsNotification dbNotification = new clsNotification();
        private static clsFile dbFile = new clsFile();

        private static System.Threading.Timer tmrCheck = null;

        // Seconds
        private static int iSecondCheck = 10;
        private static int iSecondRecheck = 3;
        private static int iSecondFTPTimeout = 3;

        // Limit
        private static int iLimitFail = 2;
        private static int iLimitGood = 2;

        // Count
        private static int iCountFail = 0;
        private static int iCountGood = 0;

        private static volatile bool fStarted = false;
        private static volatile bool fOffline = false;

        private static volatile bool fWebServer = true;
        private static volatile bool fFTPServer = true;

        public static bool IsStarted
        {
            get
            {
                return fStarted;
            }
        }

        public static bool IsOnline
        {
            get
            {
                return !fOffline;
            }
        }

        public static bool IsWebServerOnline
        {
            get
            {
                return fWebServer;
            }
        }

        public static bool IsFTPServerOnline
        {
            get
            {
                return fFTPServer;
            }
        }

        public static void Start()
        {
            Debug.WriteLine("--clsConnectionMonitor.Start--");

            if (fStarted)
            {
                return;
            }

            fStarted = true;
            fOffline = false;
            fWebServer = true;
            fFTPServer = true;
            iCountFail = 0;
            iCountGood = 0;

            tmrCheck = new System.Threading.Timer(new TimerCallback(tmrCheck_Tick), null, iSecondCheck * 1000, Timeout.Infinite);

            WriteLog("started");
        }

        public static void Stop()
        {
            Debug.WriteLine("--clsConnectionMonitor.Stop--");

            if (!fStarted)
            {
                return;
            }

            fStarted = false;

            if (tmrCheck != null)
            {
                tmrCheck.Dispose();
                tmrCheck = null;
            }

            WriteLog("stopped");
        }

        private static void tmrCheck_Tick(object state)
        {
            int iSecondNext = iSecondCheck;

            try
            {
                CheckConnection();

                // RAIDEN: WHILE OFFLINE KEEP CHECKING QUICKLY SO WE NOTICE AS SOON AS THE CONNECTION IS BACK
                if (iCountFail > 0 || iCountGood > 0 || fOffline)
                {
                    iSecondNext = iSecondRecheck;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("clsConnectionMonitor.tmrCheck_Tick, error=" + ex.Message);
            }

            try
            {
                System.Threading.Timer tmr = tmrCheck;

                if (fStarted && tmr != null)
                {
                    tmr.Change(iSecondNext * 1000, Timeout.Infinite);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("clsConnectionMonitor.tmrCheck_Tick, timer error=" + ex.Message);
            }
        }

        private static void CheckConnection()
        {
            fWebServer = isServerReachable();

            if (fWebServer)
            {
                iCountFail = 0;

                if (fOffline)
                {
                    iCountGood++;
                    WriteLog("check good " + iCountGood.ToString() + " of " + iLimitGood.ToString());

                    if (iCountGood >= iLimitGood)
                    {
                        fOffline = false;
                        iCountGood = 0;
                        WriteLog("connection restored (no balloon)");
                    }
                }
            }
            else
            {
                iCountGood = 0;

                if (!fOffline)
                {
                    iCountFail++;
                    WriteLog("check failed " + iCountFail.ToString() + " of " + iLimitFail.ToString());

                    if (iCountFail >= iLimitFail)
                    {
                        fOffline = true;
                        iCountFail = 0;

                        WriteLog("balloon lost");
                        dbNotification.Show("Connection lost", "MIS cannot reach the server. Please check your internet connection before proceeding.");
                    }
                }
            }

            bool fFTPNow = isFTPReachable();

            if (fFTPNow != fFTPServer)
            {
                if (fFTPNow)
                {
                    WriteLog("ftp server online");
                }
                else
                {
                    WriteLog("ftp server offline");
                }
            }

            fFTPServer = fFTPNow;
        }

        private static bool isServerReachable()
        {
            bool fReachable = false;

            try
            {
                if (!NetworkInterface.GetIsNetworkAvailable())
                {
                    return false;
                }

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
                Debug.WriteLine("clsConnectionMonitor.isServerReachable, error=" + ex.Message);
                fReachable = false;
            }

            return fReachable;
        }

        // RAIDEN: OWN CHECK WITH A TIMEOUT, SO A BLOCKED FTP PORT CANNOT HOLD UP THE NEXT INTERNET CHECK
        private static bool isFTPReachable()
        {
            bool fReachable = false;

            try
            {
                if (!NetworkInterface.GetIsNetworkAvailable())
                {
                    return false;
                }

                using (TcpClient client = new TcpClient())
                {
                    IAsyncResult result = client.BeginConnect(clsGlobalVariables.strFTPURL, int.Parse(clsGlobalVariables.strFTPPORT), null, null);

                    if (result.AsyncWaitHandle.WaitOne(iSecondFTPTimeout * 1000))
                    {
                        client.EndConnect(result);
                        fReachable = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("clsConnectionMonitor.isFTPReachable, error=" + ex.Message);
                fReachable = false;
            }

            return fReachable;
        }

        private static void WriteLog(string sMessage)
        {
            Debug.WriteLine("clsConnectionMonitor " + sMessage);

            try
            {
                dbFile.WriteSysytemLog("ConnectionMonitor " + sMessage);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("clsConnectionMonitor.WriteLog, error=" + ex.Message);
            }
        }
    }
}