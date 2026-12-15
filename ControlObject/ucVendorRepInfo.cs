using System.Windows.Forms;
using MIS.Model;

namespace MIS.ControlObject
{
    public partial class ucVendorRepInfo : UserControl
    {
        private clsFunction dbFunction;

        public ucVendorRepInfo()
        {
            InitializeComponent();

            dbFunction = new clsFunction();
        }

        public void loadData(modelServicing model)
        {
            dbFunction.ClearTextBox(this);

            txtVendorRepName.Text = model.FEName;
            txtVendorRepPosition.Text = model.FEPosition;
            txtVendorRepEmail.Text = model.FEEmail;
        }
    }
}