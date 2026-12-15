using System.Windows.Forms;
using MIS.Model;

namespace MIS.ControlObject
{
    public partial class ucServiceInfo : UserControl
    {
        private clsFunction dbFunction;

        public ucServiceInfo()
        {
            InitializeComponent();

            dbFunction = new clsFunction();
        }

        public void loadData(modelServicing model)
        {
            dbFunction.ClearTextBox(this);

            txtServiceNo.Text = model.ServiceNo.ToString();
            txtRequestNo.Text = model.RequestNo;
            txtIRNo.Text = model.IRNo;
            txtReferenceNo.Text = model.ReferenceNo;
            txtServiceStatus.Text = model.JobTypeStatusDescription;
            txtReqInstallationDate.Text = model.RequestDate;
            txtServiceReqDate.Text = model.ServiceReqDate;
            txtCreatedDate.Text = model.ServiceCreatedDate;
            txtCreatedTime.Text = model.ServiceCreatedTime;
            txtServiceStatusDescription.Text = model.ServiceStatusDescription;
            txtDispatchDate.Text = model.DispatchDate;
            txtDispatcher.Text = model.Dispatcher;
        }
    }
}