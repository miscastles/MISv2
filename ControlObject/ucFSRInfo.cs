using System.Windows.Forms;
using MIS.Model;

namespace MIS.ControlObject
{
    public partial class ucFSRInfo : UserControl
    {
        private clsFunction dbFunction;

        public ucFSRInfo()
        {
            InitializeComponent();

            dbFunction = new clsFunction();
        }

        public void loadData(modelServicing model)
        {
            dbFunction.ClearTextBox(this);

            txtFSRNo.Text = model.FSRNo.ToString();
            txtMFSRDate.Text = model.FSRDate;
            txtMReceiptTime.Text = model.FSRTime;
            txtMTimeArrived.Text = model.TimeArrived;
            txtMTimeStart.Text = model.TimeStart;
            txtMTimeEnd.Text = model.TimeEnd;
            txtFSRDateTime.Text = $"{model.FSRDate} {model.FSRTime}";

            txtServiceResult.Text = model.ActionMade;
            txtReason.Text = model.Reason;
            txtFSRMode.Text = dbFunction.getFSRMode(model.MobileID, model.FSRNo, model.ServiceNo);

            txtIRNo.Text = model.IRNo_fsr;
        }
    }
}