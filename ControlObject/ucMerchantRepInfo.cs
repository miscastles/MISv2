using System.Windows.Forms;
using MIS.Model;

namespace MIS.ControlObject
{
    public partial class ucMerchantRepInfo : UserControl
    {
        private clsFunction dbFunction;

        public ucMerchantRepInfo()
        {
            InitializeComponent();

            dbFunction = new clsFunction();
        }

        public void loadData(modelServicing model)
        {
            dbFunction.ClearTextBox(this);

            txtMerchRepName.Text = model.MerchantRepresentative;
            txtMerchRepPosition.Text = model.MerchantRepresentativePosition;
            txtMerchRepEmail.Text = model.MerchantRepresentativeEmail;
        }
    }
}