using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using MIS.Function;

namespace MIS
{
    public partial class frmExportProgress : Form
    {
        private readonly clsExportProgress progress;
        private readonly Action work;
        private readonly Stopwatch clock = new Stopwatch();
        private bool finished;
        private readonly bool retrieving;
        public Exception Failure { get; private set; }
        public frmExportProgress(clsExportProgress progress, Action work) : this(progress, work, false) { }

        public frmExportProgress(clsExportProgress progress, Action work, bool retrieving)
        {
            InitializeComponent();
            this.progress = progress;
            this.work = work;
            this.retrieving = retrieving;
            if (retrieving) Text = "Report Retrieval Progress";
        }
        private async void StartExport(object sender, EventArgs e)
        {
            clock.Start();
            RefreshProgress(sender, e);
            refreshTimer.Start();
            try { await Task.Run(work); }
            catch (Exception ex) { Failure = ex; }
            finally
            {
                refreshTimer.Stop();
                clock.Stop();
                finished = true;
                Close();
            }
        }
        private void RefreshProgress(object sender, EventArgs e)
        {
            long done, total;
            string stage, sheet;
            progress.Read(out done, out total, out stage, out sheet);
            lblStage.Text = stage;
            lblSheet.Text = (retrieving ? "Procedure: " : "Worksheet: ") + (string.IsNullOrEmpty(sheet) ? "—" : sheet);
            lblElapsed.Text = "Elapsed: " + clock.Elapsed.ToString(@"hh\:mm\:ss");
            if (total < 0)
            {
                bar.Style = ProgressBarStyle.Marquee;
                lblRecords.Text = retrieving ? "Records: waiting for database response" : "Records: preparing (total not yet known)";
                lblPercent.Text = "—";
            }
            else
            {
                bar.Style = ProgressBarStyle.Continuous;
                int percent = total == 0 ? 0 : (int)Math.Min(99, done * 100.0 / total);
                bar.Value = percent;
                lblPercent.Text = percent + "%";
                lblRecords.Text = string.Format("Records written: {0:N0} / {1:N0}", done, total);
            }
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!finished) e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}
