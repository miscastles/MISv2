using DocumentFormat.OpenXml.Presentation;
using MIS.Model;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static MIS.Function.AppUtilities;

namespace MIS.Controller
{
    internal class modelServicingController
    {
        private static readonly clsAPI dbAPI = new clsAPI();
        private static readonly clsFunction dbFunction = new clsFunction();
        
        public modelServicing GetMerchantDetail(int pMerchantID, int pIRIDNo)
        {
            modelServicing rMerchant = new modelServicing();

            if (pMerchantID <= 0) return rMerchant;

            string pParam = $"{pMerchantID}{clsDefines.gPipe}{pIRIDNo}";
            Cursor rCursor = Cursor.Current;

            dbAPI.ExecuteAPI("GET", "Search", "Merchant Info", pParam, "Get Info Detail", "", "GetInfoDetail");

            if (dbAPI.isNoRecordFound()) return rMerchant;

            string rInfo = clsSearch.ClassOutParamValue;

            rMerchant.isRecordExists = true;
            rMerchant.MerchantID    = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 0)));
            rMerchant.MerchantName  = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 1);
            rMerchant.Address       = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 2);
            rMerchant.Province      = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 3);
            rMerchant.Region        = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 4);
            rMerchant.City          = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 5);
            rMerchant.ContactPerson = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 6);
            rMerchant.TelNo         = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 7);
            rMerchant.Mobile        = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 8);
            rMerchant.MerchantEmail = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 9);
            rMerchant.TID           = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 10);
            rMerchant.MID           = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 11);
            rMerchant.PrimaryNum    = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 12);
            rMerchant.SecondaryNum  = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 13);
            rMerchant.AppVersion    = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 14);
            rMerchant.AppCRC        = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 15);
            rMerchant.IRIDNo        = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 16)));
            rMerchant.IRNo          = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 17);
            rMerchant.IRDate        = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 18);
            rMerchant.InstallationDate   = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 19);
            rMerchant.SpecialInstruction = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 21);
            rMerchant.IRRemarks     = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 28);
            rMerchant.ProfileInfo   = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 29);
            rMerchant.RawDataInfo   = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 30);
            rMerchant.IRStatusDescription = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 32);
            rMerchant.ProfileConfigInfo   = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 34);
            rMerchant.ZoneID              = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 36)));

            GetMerchantCurrentTerminalSN(rMerchant);
            GetMerchantCurrentSIMSN(rMerchant);

            return rMerchant;
        }

        public modelServicing GetClientDetail(int pClientID)
        {
            modelServicing rClient = new modelServicing();

            if (pClientID <= 0) return rClient;

            dbAPI.ExecuteAPI("GET", "Search", "Client Info", pClientID.ToString(), "Get Info Detail", "", "GetInfoDetail");

            if (dbAPI.isNoRecordFound()) return rClient;

            string rInfo = clsSearch.ClassOutParamValue;

            rClient.isRecordExists = true;

            rClient.ClientID = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 0)));
            rClient.ClientName = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 1);
            rClient.ClientAddress = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 2);
            rClient.ClientContactPerson = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 6);
            rClient.ClientTelNo = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 7);
            rClient.ClientMobile = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 8);
            rClient.ClientEmail = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 9);
            rClient.ClientCode = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 11);

            return rClient;
        }

        public modelServicing GetServicingDetails(int pServiceNo)
        {
            modelServicing rServicing = new modelServicing();

            if (pServiceNo <= 0)
            {
                return rServicing;
            }

            dbAPI.ExecuteAPI("GET", "Search", "Servicing Info", pServiceNo.ToString(), "Get Info Detail", "", "GetInfoDetail");

            if (dbAPI.isNoRecordFound())
            {
                return rServicing;
            }

            string rInfo = clsSearch.ClassOutParamValue;

            rServicing.isRecordExists = true;

            rServicing.ServiceNo = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 0)));
            rServicing.RequestNo = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 2);
            rServicing.ReferenceNo = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 3);
            rServicing.ProcessedBy = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 6);
            rServicing.ProcessedDate = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 7);
            rServicing.JobType = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 12)));
            rServicing.JobTypeDescription = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 13);
            rServicing.JobTypeStatusDescription = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 14);
            rServicing.Remarks = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 15);
            rServicing.AppVersion = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 16);
            rServicing.AppCRC = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 17);
            rServicing.ServiceJobTypeDescription = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 18);
            rServicing.ServiceStatus = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 19)));
            rServicing.ServiceReqDate = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 21);
            rServicing.ServiceReqTime = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 22);
            rServicing.ReqInstallationDate = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 23);
            rServicing.FSRNo = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 25)));
            rServicing.ScheduleDate = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 26);
            rServicing.ProblemReported = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 27);
            rServicing.RMInstruction = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 28);
            rServicing.Dispatcher = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 29);
            rServicing.DispatchDateTime = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 30);
            rServicing.DispatchDate = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 31);
            rServicing.DispatchTime = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 32);
            rServicing.IRNo = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 33);
            rServicing.ServiceStatusDescription = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 35);
            rServicing.TicketStatus = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 36)));
            rServicing.CreatedDate = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 39);
            rServicing.CreatedTime = dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 40);
            rServicing.DispatchID = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 41)));
            rServicing.AssistNo = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 45)));
            rServicing.ProblemNo = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 46)));
            rServicing.isProject = int.Parse(dbFunction.CheckAndSetNumericValue(dbFunction.getDelimitedString(rInfo, clsFunction.cPipe, 48)));

            return rServicing;
        }

        public modelServicing GetServicingAdditionalInfo(int pServiceNo, int pIRIDNo)
        {
            if (pServiceNo <= 0)
            {
                return new modelServicing();
            }

            modelServicing rServicing = null;
            Cursor rCursor = Cursor.Current;

            string rJson = dbAPI.getInfoDetailJSON("Search", "Merchant Servicing Info", $"{pServiceNo}{clsDefines.gPipe}{pIRIDNo}");
            rServicing = JFunc.Deserialized<modelServicing>(rJson);

            if (rServicing == null)
            {
                return new modelServicing();
            }

            rServicing.isRecordExists = true;
            return rServicing;
        }

        public modelServicingSN GetServicingSNDetails(int pServiceNo)
        {
            if (pServiceNo <= 0) return new modelServicingSN();

            string rJson = dbAPI.getInfoDetailJSON("Search", "Servicing SN Detail", pServiceNo.ToString());

            modelServicingSN rSN = JFunc.Deserialized<modelServicingSN>(rJson);

            if (rSN == null) return new modelServicingSN();

            rSN.isRecordExists = true;
            return rSN;
        }

        private void GetMerchantCurrentTerminalSN(modelServicing pServicing)
        {
            dbAPI.ExecuteAPI("GET", "Search", "Merchant Current Terminal SN", pServicing.IRIDNo.ToString(), "Get Info Detail", "", "GetInfoDetail");

            if (dbAPI.isNoRecordFound())
            {
                return;
            }

            string[] rParts = clsSearch.ClassOutParamValue.Split('|');

            if (rParts.Length < 3)
            {
                return;
            }

            int.TryParse(rParts[1], out int rTerminalID);

            pServicing.AssignedTerminalID = rTerminalID;
            pServicing.AssignedTerminalSN = rParts[2];
        }

        private void GetMerchantCurrentSIMSN(modelServicing pServicing)
        {
            dbAPI.ExecuteAPI("GET", "Search", "Merchant Current SIM SN", pServicing.IRIDNo.ToString(), "Get Info Detail", "", "GetInfoDetail");

            if (dbAPI.isNoRecordFound())
            {
                return;
            }

            string[] rParts = clsSearch.ClassOutParamValue.Split('|');

            if (rParts.Length < 3)
            {
                return;
            }

            int.TryParse(rParts[1], out int rSIMID);

            pServicing.AssignedSIMID = rSIMID;
            pServicing.AssignedSIMSN = rParts[2];
        }

        public List<modelServicing> GetUnclosedTicketList()
        {
            List<modelServicing> rList = new List<modelServicing>();

            dbAPI.ExecuteAPI("GET", "View", "Unclosed Ticket List", "", "Advance Detail", "", "ViewAdvanceDetail");

            if (dbAPI.isNoRecordFound()) return rList;

            for (int i = 0; i < clsArray.ID.Length; i++)
            {
                modelServicing rItem = JFunc.Deserialized<modelServicing>(clsArray.detail_info[i]);

                if (rItem != null) rList.Add(rItem);
            }

            return rList;
        }
    }
}