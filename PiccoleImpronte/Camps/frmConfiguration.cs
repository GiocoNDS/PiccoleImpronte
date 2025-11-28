using System;
using System.Windows.Forms;

namespace PiccoleImpronte.Camps
{
    public partial class frmConfiguration : Form
    {
        private TypeOfCamps _type;

        public frmConfiguration(TypeOfCamps type)
        {
            InitializeComponent();
            _type = type;
        }

        private void dtStartDate_ValueChanged(object sender, EventArgs e)
        {
            dtStartDate.Value = dtEndDate.Value;
        }
        private void dtEndDate_ValueChanged(object sender, EventArgs e)
        {
            if (dtStartDate.Value < dtEndDate.Value)
                dtEndDate.Value = dtStartDate.Value;
        }

        private void btnNewCamp_Click(object sender, EventArgs e)
        {
            var c = new Camp(_type);
            c.SaveConfiguration(dtStartDate.Value, dtStartDate.Value, (double)numCanteen.Value, (double)numDeposit.Value,
                 (double)numCostForWeekMorning.Value, (double)numCostForWeekLunch.Value, (double)numCostForWeekDay.Value,
                 (double)numCostForOneDayMorning.Value, (double)numCostForOneDayLunch.Value, (double)numCostForWeekOneDay.Value,
                 (double)numDiscountTwoWeek.Value, (double)numDiscountThreeWeek.Value, (double)numDiscountFourWeek.Value, (double)numDiscountParent.Value);
        }
    }
}
