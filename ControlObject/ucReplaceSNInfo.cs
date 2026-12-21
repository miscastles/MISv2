using System.Windows.Forms;
using MIS.Model;

namespace MIS.ControlObject
{
    public partial class ucReplaceSNInfo : UserControl
    {
        private clsFunction dbFunction;

        public ucReplaceSNInfo()
        {
            InitializeComponent();

            dbFunction = new clsFunction();
        }

        public void loadData(modelServicing model)
        {
            dbFunction.ClearTextBox(this);

            txtTerminalID.Text = model.ReplaceTerminalID.ToString();
            txtSIMID.Text = model.ReplaceSIMID.ToString();
            txtRepTerminalSN.Text = model.ReplaceTerminalSN;
            txtRepTerminalType.Text = model.ReplaceTerminalType;
            txtRepTerminalModel.Text = model.ReplaceTerminalModel;
            txtRepSIMSN.Text = model.ReplaceSIMSN;
            txtRepSIMCarrier.Text = model.ReplaceSIMCarrier;
        }
    }
}