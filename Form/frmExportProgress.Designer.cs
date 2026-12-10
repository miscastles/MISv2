namespace MIS
{
    partial class frmExportProgress
    {
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.Label lblStage;
        private System.Windows.Forms.Label lblSheet;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.Label lblElapsed;
        private System.Windows.Forms.Label lblPercent;
        private System.Windows.Forms.ProgressBar bar;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            refreshTimer = new System.Windows.Forms.Timer(components);
            this.SuspendLayout();
            refreshTimer.Interval = 200;
            refreshTimer.Tick += new System.EventHandler(this.RefreshProgress);
            this.lblStage = new System.Windows.Forms.Label();
            this.lblStage.Location = new System.Drawing.Point(20, 18);
            this.lblStage.Size = new System.Drawing.Size(450, 26);
            this.lblStage.Name = "lblStage";
            this.lblStage.Text = "Preparing export";
            this.lblSheet = new System.Windows.Forms.Label();
            this.lblSheet.Location = new System.Drawing.Point(20, 53);
            this.lblSheet.Size = new System.Drawing.Size(450, 26);
            this.lblSheet.Name = "lblSheet";
            this.lblSheet.Text = "Worksheet: —";
            this.lblRecords = new System.Windows.Forms.Label();
            this.lblRecords.Location = new System.Drawing.Point(20, 86);
            this.lblRecords.Size = new System.Drawing.Size(450, 26);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Text = "Records: preparing";
            this.lblElapsed = new System.Windows.Forms.Label();
            this.lblElapsed.Location = new System.Drawing.Point(20, 155);
            this.lblElapsed.Size = new System.Drawing.Size(350, 26);
            this.lblElapsed.Name = "lblElapsed";
            this.lblElapsed.Text = "Elapsed: 00:00:00";
            this.lblPercent = new System.Windows.Forms.Label();
            this.lblPercent.Location = new System.Drawing.Point(410, 155);
            this.lblPercent.Size = new System.Drawing.Size(60, 26);
            this.lblPercent.Name = "lblPercent";
            this.lblPercent.Text = "—";
            bar = new System.Windows.Forms.ProgressBar();
            bar.Location = new System.Drawing.Point(20, 120);
            bar.Size = new System.Drawing.Size(450, 23);
            bar.Name = "bar";
            bar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.Controls.Add(this.lblStage);
            this.Controls.Add(this.lblSheet);
            this.Controls.Add(this.lblRecords);
            this.Controls.Add(this.lblElapsed);
            this.Controls.Add(this.lblPercent);
            this.Controls.Add(this.bar);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(490, 195);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ControlBox = false;
            ShowInTaskbar = false;
            Text = "Excel Export Progress";
            this.Name = "frmExportProgress";
            this.Shown += new System.EventHandler(this.StartExport);
            this.ResumeLayout(false);
        }
    }
}
