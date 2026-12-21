using MIS.Model;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace MIS.Controller
{
    internal class modelOCRController
    {
        private static readonly clsFile dbFile = new clsFile();

        private static readonly string[] pTransactionAmountKeywords =
        {
            "TOTAL AMOUNT DUE", "TOTAL BALANCE DUE", "AMOUNT DUE", "BALANCE DUE",
            "GRAND TOTAL", "TOTAL PAYABLE", "AMOUNT PAYABLE", "INVOICE TOTAL",
            "RECEIPT TOTAL", "ORDER TOTAL", "TOTAL SALES", "SALE TOTAL",
            "TOTAL PURCHASE", "TOTAL CHARGES", "TOTAL BILL", "BILL TOTAL",
            "TOTAL COST", "TOTAL AMOUNT", "TOTAL AMT", "TOTAL DUE",
            "NET TOTAL", "NET AMOUNT", "NET PAYABLE", "AMOUNT PAID",
            "PAID AMOUNT", "TOTAL PAID", "PAYMENT AMOUNT", "CHARGED AMOUNT",
            "TOTAL FARE", "TRIP FARE",
            "TOTAL", "AMOUNT", "AMT", "PAYABLE", "FARE"
        };

                private static readonly string[] pTransactionDateKeywords =
                {
            "DATE OF TRANSACTION", "TRANSACTION DATE", "TRANSACTION DATETIME", "TRANSACTION DATE TIME",
            "TRANS DATE", "TRX DATE", "TXN DATE", "TX DATE",
            "RECEIPT DATE", "OFFICIAL RECEIPT DATE", "OR DATE", "PURCHASE DATE",
            "SALE DATE", "SALES DATE", "INVOICE DATE", "BILL DATE",
            "PAYMENT DATE", "PAID DATE", "ORDER DATE", "BUSINESS DATE",
            "SERVICE DATE", "ISSUE DATE", "ISSUED DATE", "DOCUMENT DATE",
            "POSTING DATE", "SETTLEMENT DATE",
            "DATE TIME", "DATE/TIME", "DATETIME", "DATE"
        };

                private static readonly string[] pTransactionDateFormats =
                {
            "MM/dd/yyyy", "M/d/yyyy", "dd/MM/yyyy", "d/M/yyyy",
            "MM-dd-yyyy", "M-d-yyyy", "dd-MM-yyyy", "d-M-yyyy",
            "yyyy-MM-dd", "yyyy/MM/dd", "yyyy.MM.dd",
            "dd MMM yyyy", "d MMM yyyy", "MMM dd yyyy", "MMM d yyyy",
            "MMM dd, yyyy", "MMM d, yyyy",
            "dd MMMM yyyy", "d MMMM yyyy", "MMMM dd yyyy", "MMMM d yyyy",
            "MMMM dd, yyyy", "MMMM d, yyyy"
};

        public modelOCR GetOCRResult(string pImagePath)
        {
            modelOCR rOCR = new modelOCR();

            string pOCRExePath = Path.Combine(dbFile.sOCRServicePath, "ocr-service.exe");
            string pOCROutput = clsDefines.gNull;

            if (!isValidOCRRequest()) return rOCR;

            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = pOCRExePath,
                    Arguments = "\"" + pImagePath + "\"",
                    WorkingDirectory = Path.GetDirectoryName(pOCRExePath),
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    StandardOutputEncoding = Encoding.UTF8
                };

                using (Process ocrProcess = Process.Start(startInfo))
                {
                    Task<string> readTask = ocrProcess.StandardOutput.ReadToEndAsync();

                    // raiden - toolong just cut ok
                    if (!ocrProcess.WaitForExit(60000))
                    {
                        ocrProcess.Kill();
                        return setError("ocr-service timed out.");
                    }

                    if (readTask.Wait(5000)) pOCROutput = readTask.Result;
                }

                int iJsonStart = pOCROutput.IndexOf('{');

                if (iJsonStart < 0)
                {
                    return setError("ocr-service returned no JSON.");
                }

                modelOCR rResult = JsonConvert.DeserializeObject<modelOCR>(pOCROutput.Substring(iJsonStart));

                if (rResult == null)
                {
                    return setError("ocr-service returned an empty reply.");
                }

                if (rResult.isSuccess)
                {
                    rResult.Amount = getTransactionAmount(rResult.Text);
                    rResult.ReceiptDate = getTransactionDate(rResult.Text);
                }

                return rResult;
            }
            catch (Exception ex)
            {
                return setError(ex.Message);
            }

            bool isValidOCRRequest()
            {
                if (string.IsNullOrWhiteSpace(pImagePath) || !File.Exists(pImagePath))
                {
                    setError("Image not found: " + pImagePath);
                    return false;
                }

                if (!File.Exists(pOCRExePath))
                {
                    setError("ocr-service.exe not found: " + pOCRExePath);
                    return false;
                }

                return true;
            }

            modelOCR setError(string pMessage)
            {
                Debug.WriteLine("GetOCRResult - " + pMessage);

                rOCR.isSuccess = false;
                rOCR.Error = pMessage;

                return rOCR;
            }
        }


       public System.Drawing.Bitmap GetPreview(string pImagePath)
        {
            if (string.IsNullOrWhiteSpace(pImagePath) || !File.Exists(pImagePath)) return null;

            using (OpenCvSharp.Mat sourceImage = OpenCvSharp.Cv2.ImRead(pImagePath, OpenCvSharp.ImreadModes.Color))
            {
                if (sourceImage.Empty()) return null;

                return OpenCvSharp.Extensions.BitmapConverter.ToBitmap(sourceImage);
            }
        }

        private decimal? getTransactionAmount(string pOCRText)
        {
            if (string.IsNullOrWhiteSpace(pOCRText)) return null;

            string[] pOCRLines = pOCRText.Split(new string[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string pAmountText in pTransactionAmountKeywords)
            {
                if (string.IsNullOrWhiteSpace(pAmountText)) continue;

                string pNormalizedAmountText = normalizeOCRSearchText(pAmountText);

                for (int i = 0; i < pOCRLines.Length; i++)
                {
                    string[] pWords = normalizeOCRSearchText(pOCRLines[i]).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (!pWords.Contains(pNormalizedAmountText))
                    {
                        continue;
                    }

                    string pTextToCheck = pOCRLines[i];

                    if (i + 1 < pOCRLines.Length) pTextToCheck += " " + pOCRLines[i + 1];
                    if (i + 2 < pOCRLines.Length) pTextToCheck += " " + pOCRLines[i + 2];

                    Match pAmountMatch = Regex.Match(
                        pTextToCheck,
                        @"(?:₱|PHP|PESO(?:S)?|P)?\s*" +
                        @"([0-9][0-9,\s]*\.\s*[0-9]{2})\b",
                        RegexOptions.IgnoreCase);

                    if (!pAmountMatch.Success) continue;

                    decimal dAmount;

                    if (decimal.TryParse(pAmountMatch.Groups[1].Value.Replace(" ", "").Replace(",", ""), NumberStyles.Number, CultureInfo.InvariantCulture, out dAmount))
                    {
                        Debug.WriteLine("getTransactionAmount - Amount: " + dAmount.ToString("0.00"));
                        return dAmount;
                    }
                }
            }

            Match pFallbackMatch = Regex.Match(
                pOCRText,
                @"(?:PHP|PESO(?:S)?|P|₱)\s*[:\-]?\s*" +
                @"([0-9][0-9,\s]*\.\s*[0-9]{2})",
                RegexOptions.IgnoreCase);

            if (pFallbackMatch.Success)
            {
                decimal dAmount;

                if (decimal.TryParse(pFallbackMatch.Groups[1].Value.Replace(" ", "").Replace(",", ""), NumberStyles.Number, CultureInfo.InvariantCulture, out dAmount))
                {
                    return dAmount;
                }
            }

            return null;
        }

        private string getTransactionDate(string pOCRText)
        {
            if (string.IsNullOrWhiteSpace(pOCRText)) return clsDefines.gNull;

            string[] pOCRLines = pOCRText.Split(new string[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string pDateText in pTransactionDateKeywords)
            {
                string pNormalizedDateText = normalizeOCRSearchText(pDateText);

                for (int i = 0; i < pOCRLines.Length; i++)
                {
                    if (!normalizeOCRSearchText(pOCRLines[i]).Contains(pNormalizedDateText)) continue;

                    string pTextToCheck = pOCRLines[i];

                    if (i + 1 < pOCRLines.Length) pTextToCheck += " " + pOCRLines[i + 1];
                    if (i + 2 < pOCRLines.Length) pTextToCheck += " " + pOCRLines[i + 2];

                    string pTransactionDate = getFirstVisibleDate(pTextToCheck);

                    if (!string.IsNullOrWhiteSpace(pTransactionDate)) return pTransactionDate;
                }
            }

            return getFirstVisibleDate(pOCRText);
        }

        private string[] getReceiptOCRText(string pPropertyName)
        {
            try
            {
                string pConfigPath = Path.Combine(dbFile.sOCRServicePath, "receiptOCR.json");

                if (!File.Exists(pConfigPath))
                {
                    Debug.WriteLine("Receipt OCR configuration was not found: " + pConfigPath);
                    return new string[0];
                }

                JToken pToken = JObject.Parse(File.ReadAllText(pConfigPath))[pPropertyName];

                if (pToken == null || pToken.Type != JTokenType.Array)
                {
                    Debug.WriteLine("Receipt OCR property was not found or is not an array: " + pPropertyName);
                    return new string[0];
                }

                return pToken
                    .Values<string>()
                    .Where(pValue => !string.IsNullOrWhiteSpace(pValue))
                    .Select(pValue => pValue.Trim())
                    .ToArray();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Unable to read receipt OCR configuration: " + ex.Message);
                return new string[0];
            }
        }

        private string normalizeOCRSearchText(string pText)
        {
            if (string.IsNullOrWhiteSpace(pText)) return clsDefines.gNull;
            return Regex.Replace(pText.ToUpperInvariant(), @"[^A-Z0-9]+", " ").Trim();
        }

        private string getFirstVisibleDate(string pText)
        {
            if (string.IsNullOrWhiteSpace(pText)) return clsDefines.gNull;

            string pMonthText =
                @"(?:JAN(?:UARY)?|" +
                @"FEB(?:RUARY)?|" +
                @"MAR(?:CH)?|" +
                @"APR(?:IL)?|" +
                @"MAY|" +
                @"JUN(?:E)?|" +
                @"JUL(?:Y)?|" +
                @"AUG(?:UST)?|" +
                @"SEP(?:TEMBER)?|" +
                @"OCT(?:OBER)?|" +
                @"NOV(?:EMBER)?|" +
                @"DEC(?:EMBER)?)";

            string pDatePattern =
                @"\b(?:" +
                @"(?:19|20)\d{2}[-/.]\d{1,2}[-/.]\d{1,2}|" +
                @"\d{1,2}[-/.]\d{1,2}[-/.](?:\d{2}|\d{4})|" +
                pMonthText +
                @"[\s.]*\d{1,2}[\s.,]+(?:\d{2}|\d{4})|" +
                @"\d{1,2}\s+" +
                pMonthText +
                @"\s+(?:\d{2}|\d{4})" +
                @")\b";

            Match pDateMatch = Regex.Match(pText, pDatePattern, RegexOptions.IgnoreCase);

            if (!pDateMatch.Success) return clsDefines.gNull;

            string pDateText = pDateMatch.Value.Trim();
            string pNormalizedDate = normalizeTransactionDate(pDateText);

            Debug.WriteLine("getFirstVisibleDate - OCR Date: " + pDateText + " -> " + pNormalizedDate);

            return pNormalizedDate;
        }

        private string normalizeTransactionDate(string pReceiptDate)
        {
            if (string.IsNullOrWhiteSpace(pReceiptDate)) return "0000-00-00";

            if (Regex.IsMatch(pReceiptDate, "[A-Za-z]"))
            {
                pReceiptDate = Regex.Replace(pReceiptDate, @"[.,\s]+", " ").Trim();
            }

            DateTime dReceiptDate;

            if (!DateTime.TryParseExact(pReceiptDate.Trim(), pTransactionDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dReceiptDate))
            {
                Debug.WriteLine("Invalid receipt date: [" + pReceiptDate + "]");
                return "0000-00-00";
            }

            // Prevent invalid OCR/parsing results such as 3017-07-06
            if (dReceiptDate.Year < 2000 || dReceiptDate.Year > DateTime.Now.Year + 1)
            {
                Debug.WriteLine("Invalid receipt date year: [" + pReceiptDate + "] -> " + dReceiptDate.ToString("yyyy-MM-dd"));
                return "0000-00-00";
            }

            return dReceiptDate.ToString(clsFunction.sValueDateFormat);
        }
    }
}