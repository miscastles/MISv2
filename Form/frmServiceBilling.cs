using MIS.Controller;
using MIS.Model;
using Newtonsoft.Json;
using System.Collections.Generic;
using System;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using static MIS.Function.AppUtilities;

namespace MIS
{
    public partial class frmServiceBilling : Form
    {
        private modelServiceBillingController modelBillingController = new modelServiceBillingController();
        private modelServiceBilling modelServiceBilling = new modelServiceBilling();

        private readonly clsFunction dbFunction;
        private readonly clsNotification dbNotification;

        private string pSelectedCoverage = "";   

        public frmServiceBilling()
        {
            InitializeComponent();

            dbFunction = new clsFunction();
            dbNotification = new clsNotification();
        }

        private void frmServiceBilling1_Load(object sender, EventArgs e)
        {
            InitializeForm();
            
            void InitializeForm()
            {
                DateTime rLastMonth = DateTime.Today.AddMonths(-1);
                dtBillingStart.Value = new DateTime(rLastMonth.Year, rLastMonth.Month, 1);
                dtBillingEnd.Value   = new DateTime(rLastMonth.Year, rLastMonth.Month, DateTime.DaysInMonth(rLastMonth.Year, rLastMonth.Month));

                modelServiceBilling.BillingTypes = modelBillingController.GetBillingTypeList();
                dbFunction.FillComboBox(cboBillingType, modelServiceBilling.BillingTypes, "Description", "ID");
            }
        }

        // raiden code crazy
        private void btnGenerateBilling_Click(object sender, EventArgs e)
        {
            if (!isValid()) return;

            int pBillingTypeID = (int)cboBillingType.SelectedValue;
            string pDescription = textBox8.Text.Trim();
            string pDiscount = txtBillingDiscount.Text.Trim() == "0" ? "" : txtBillingDiscount.Text.Trim();

            List<string> rExcluded = new List<string>();

            foreach (ListViewItem rItem in lvwExcluded.Items)
            {
                rExcluded.Add(rItem.SubItems[1].Text);
            }

            string pResult = $"{JsonConvert.SerializeObject(rExcluded)}{clsDefines.gPipe}{pDescription}{clsDefines.gPipe}{pDiscount}{clsDefines.gPipe}{pSelectedCoverage}";

            modelBillingController.GenerateInvoice(pBillingTypeID, pResult,
                                                   txtBillingReferenceNo.Text.Trim(),
                                                   txtBillingTerm.Text.Trim(),
                                                   dtBillingStart.Value.ToString("dd-MMM-yy"),
                                                   dtBillingEnd.Value.ToString("dd-MMM-yy"));

            bool isValid()
            {
                bool fValid = true;

                if (cboBillingType.SelectedValue == null)
                {
                    fValid = false;
                }

                if (fValid && lvwIncluded.Items.Count == 0)
                {
                    dbFunction.SetMessageBox("No included records to bill.", clsDefines.FIELD_CHECK_MSG, clsFunction.IconType.iInformation);
                    fValid = false;
                }

                if (fValid && txtBillingReferenceNo.Text.Trim().Length == 0)
                {
                    dbFunction.SetMessageBox("Reference No is required.", clsDefines.FIELD_CHECK_MSG, clsFunction.IconType.iInformation);
                    fValid = false;
                }

                if (fValid)
                {
                    fValid = dbFunction.fPromptConfirmation($"Generate {cboBillingType.Text} invoice?\n\nIncluded : {lvwIncluded.Items.Count:N0}\nExcluded : {lvwExcluded.Items.Count:N0}");
                }

                if (fValid && txtBillingDiscount.Text.Trim().Length > 0 && !decimal.TryParse(txtBillingDiscount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out _))
                {
                    dbFunction.SetMessageBox("Discount must be a number.", clsDefines.FIELD_CHECK_MSG, clsFunction.IconType.iInformation);
                    fValid = false;
                }

                return fValid;
            }
        }

        private async void cboBillingType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (!isValid()) return;

            void initialize()
            {
                Cursor = Cursors.WaitCursor;
                setRecordLabels("Loading records...", 0, 0);
            }

            initialize();

            int pBillingTypeID = (int)cboBillingType.SelectedValue;
            await getBillingRecords(pBillingTypeID, "");

            DataTable rHistory = await modelBillingController.GetBillingHistory(pBillingTypeID);

            // init history data
            lvwBillingHistory.BeginUpdate();
            SetListViewData(lvwBillingHistory, rHistory, null, null);
            dbFunction.ListViewAlternateBackColor(lvwBillingHistory);
            lvwBillingHistory.EndUpdate();

            bool isValid()
            {
                bool fValid = true;

                if (cboBillingType.SelectedIndex < 0)
                {
                    fValid = false;
                }

                if (cboBillingType.SelectedValue == null)
                {
                    fValid = false;
                }

                return fValid;
            }
        }

        private async Task getBillingRecords(int pBillingID, string pCoverage)
        {
            Cursor = Cursors.WaitCursor;
            setRecordLabels("Loading records...", 0, 0);

            try
            {
                Cursor = Cursors.WaitCursor;
                cboBillingType.Enabled = false;
                lvwBillingHistory.Enabled = false;
                btnGenerateBilling.Enabled = false;

                DataTable rSummary = new DataTable();

                switch (pBillingID)
                {
                    case 1: // LEASING
                        rSummary = await modelBillingController.GetBillingSummary("Leasing-Summary", pCoverage);
                        break;

                    case 2: // SERVICING
                        rSummary = await modelBillingController.GetBillingSummary("Service-Summary", pCoverage);
                        break;

                    case 3: // TLE
                        rSummary = await modelBillingController.GetBillingSummary("TLE-Summary", pCoverage);
                        break;

                    case 4: // WAREHOUSE
                        rSummary = await modelBillingController.GetBillingSummary("Warehouse-Summary", pCoverage);
                        break;
                }

                // init lvw data riaden
                lvwIncluded.BeginUpdate();
                SetListViewData(lvwIncluded, rSummary, null, null);
                dbFunction.ListViewAlternateBackColor(lvwIncluded);
                lvwIncluded.EndUpdate();

                lvwExcluded.Clear();
                lvwExcluded.View = View.Details;

                foreach (ColumnHeader rHeader in lvwIncluded.Columns)
                {
                    lvwExcluded.Columns.Add(rHeader.Text, rHeader.Width);
                }

                // selected month
                DateTime rMonth = DateTime.Today.AddMonths(-1);

                if (DateTime.TryParseExact(pCoverage, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime rParsed))
                {
                    rMonth = rParsed;
                }

                lblSubHeader.Text = $"{cboBillingType.Text} - {rMonth:MMMM yyyy}".ToUpper();

                pSelectedCoverage = pCoverage;

                setRecordLabels("Records loaded", lvwIncluded.Items.Count, lvwExcluded.Items.Count);
            }
            finally
            {
                Cursor = Cursors.Default;
                cboBillingType.Enabled = true;
                lvwBillingHistory.Enabled = true;
                btnGenerateBilling.Enabled = true;

                Cursor = Cursors.Default;
            }
        }

        private void setRecordLabels(string pStatus, int pIncluded, int pExcluded)
        {
            lblStatus.Text = pStatus;
            lblIncludedRecords.Text = pIncluded.ToString("N0");
            lblExcludedRecords.Text = pExcluded.ToString("N0");
            lblTotalRecords.Text = (pIncluded + pExcluded).ToString("N0");
        }

        private async void dgvBillingHistory_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DateTime rCoverage = DateTime.MinValue;

            if (!isValid()) return;

            int pBillingTypeID = (int)cboBillingType.SelectedValue;

            await getBillingRecords(pBillingTypeID, rCoverage.ToString("yyyy-MM-dd"));

            bool isValid()
            {
                bool fValid = true;
                int pColumn = -1;

                if (lvwBillingHistory.SelectedItems.Count == 0)
                {
                    fValid = false;
                }

                if (cboBillingType.SelectedValue == null)
                {
                    fValid = false;
                }

                if (fValid)
                {
                    foreach (ColumnHeader rHeader in lvwBillingHistory.Columns)
                    {
                        if (rHeader.Text == "Coverage")
                        {
                            pColumn = rHeader.Index;
                        }
                    }

                    if (pColumn < 0)
                    {
                        fValid = false;
                    }
                }

                if (fValid)
                {
                    string pText = lvwBillingHistory.SelectedItems[0].SubItems[pColumn].Text;

                    fValid = DateTime.TryParseExact(pText, "MMMM yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out rCoverage);
                }

                return fValid;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private async void lvwBillingHistory_DoubleClick(object sender, EventArgs e)
        {
            DateTime rCoverage = DateTime.MinValue;
            string pCoverageText = "";

            if (!isValid()) return;

            int pBillingTypeID = (int)cboBillingType.SelectedValue;

            await getBillingRecords(pBillingTypeID, rCoverage.ToString("yyyy-MM-dd"));

            dbNotification.Show("Billing records loaded", $"{cboBillingType.Text} - {pCoverageText}: {lvwIncluded.Items.Count} record(s).", this);

            bool isValid()
            {
                bool fValid = true;
                int pColumn = -1;

                if (lvwBillingHistory.SelectedItems.Count == 0)
                {
                    fValid = false;
                }

                if (cboBillingType.SelectedValue == null)
                {
                    fValid = false;
                }

                if (fValid)
                {
                    foreach (ColumnHeader rHeader in lvwBillingHistory.Columns)
                    {
                        if (rHeader.Text == "Coverage")
                        {
                            pColumn = rHeader.Index;
                        }
                    }

                    if (pColumn < 0)
                    {
                        fValid = false;
                    }
                }

                if (fValid)
                {
                    pCoverageText = lvwBillingHistory.SelectedItems[0].SubItems[pColumn].Text;

                    fValid = DateTime.TryParseExact(pCoverageText, "MMMM yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out rCoverage);
                }

                if (fValid)
                {
                    string pMessage = "Load Billing Records\n\n" +
                                      $"Billing    : {cboBillingType.Text}\n" +
                                      $"Coverage   : {pCoverageText}\n\n" +
                                      "Note: This may take a few minutes.\n" +
                                      "Do you want to continue?";

                    fValid = dbFunction.fPromptConfirmation(pMessage);
                }

                return fValid;
            }
        }

        private void lvwIncluded_DoubleClick(object sender, EventArgs e)
        {
            if (!isValid()) return;

            ListViewItem rItem = lvwIncluded.SelectedItems[0];
            lvwIncluded.Items.Remove(rItem);
            lvwExcluded.Items.Add(rItem);

            setRecordLabels("Record included", lvwIncluded.Items.Count, lvwExcluded.Items.Count);

            bool isValid()
            {
                bool fValid = true;

                if (lvwIncluded.SelectedItems.Count == 0)
                {
                    fValid = false;
                }

                if (fValid)
                {
                    string pMessage = $"EXCLUDE {cboBillingType.Text} Record\n\n" +
                                      $"Record ID  : {lvwIncluded.SelectedItems[0].SubItems[1].Text}\n\n" +
                                      "This will move the record to the excluded list.\n" +
                                      "Do you want to continue?";

                    fValid = dbFunction.fPromptConfirmation(pMessage);
                }

                return fValid;
            }
        }

        private void lvwExcluded_DoubleClick(object sender, EventArgs e)
        {
            if (!isValid()) return;

            ListViewItem rItem = lvwExcluded.SelectedItems[0];

            lvwExcluded.Items.Remove(rItem);
            lvwIncluded.Items.Add(rItem);

            setRecordLabels("Record included", lvwIncluded.Items.Count, lvwExcluded.Items.Count);

            bool isValid()
            {
                bool fValid = true;

                if (lvwExcluded.SelectedItems.Count == 0)
                {
                    fValid = false;
                }

                if (fValid)
                {
                    string pMessage = $"INCLUDE {cboBillingType.Text} Record\n\n" +
                                      $"Record ID  : {lvwExcluded.SelectedItems[0].SubItems[1].Text}\n\n" +
                                      "This will move the record back to the included list.\n" +
                                      "Do you want to continue?";

                    fValid = dbFunction.fPromptConfirmation(pMessage);
                }

                return fValid;
            }
        }
    }
}