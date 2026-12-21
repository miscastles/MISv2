using MIS.Model;
using System.Windows.Forms;

namespace MIS.ControlObject
{
    public partial class ucCurrentSNInfo : UserControl
    {
        private clsFunction dbFunction;

        public ucCurrentSNInfo()
        {
            InitializeComponent();

            dbFunction = new clsFunction();
        }

        public void loadData(modelServicing model)
        {
            dbFunction.ClearTextBox(this);

            txtTerminalID.Text = model.TerminalID.ToString();
            txtSIMID.Text = model.SIMID.ToString();
            txtCurTerminalSN.Text = model.TerminalSN;
            txtCurTerminalType.Text = model.TerminalType;
            txtCurTerminalModel.Text = model.TerminalModel;
            txtCurSIMSN.Text = model.SIMSN;
            txtCurSIMCarrier.Text = model.SIMCarrier;
        }
    }
}