using PiccoleImpronte.Classes;
using System;
using System.Windows.Forms;

namespace PiccoleImpronte.Forms
{
    public partial class FrmBirthday : Form
    {
        private Birthday _birthday;
        private decimal amount;
        public bool frmOpened;

        #region Load Form
        public FrmBirthday(Birthday birthday)
        {
            InitializeComponent();
            _birthday = birthday;
        }

        private void FrmBirthday_Load(object sender, EventArgs e)
        {
            this.Text = $"{_birthday.FirstName} {_birthday.LastName}";
            this.BackColor = Utility.GetColorToRoom(_birthday.TypeOfPrenotation);
            numCildren.Value = _birthday.NumOfChildren;
            numCildren.Maximum = _birthday.NumMaxChildren;
            string extra1 = _birthday.CleaningRoom ? Utility.ExtraCleaning : "";
            string extra2 = _birthday.ExtraTime > (decimal)0.0 ? Utility.ExtraTime : "";
            lblBillingData.Text = string.Format(Utility.frmLayout, _birthday.FirstName, _birthday.LastName, _birthday.PhoneNumber, extra1, extra2);
            numAmount.Value = amount = _birthday.GetCalculationPayment() - _birthday.Deposit;
            grpPayBirthday.Visible = amount > 0 && !_birthday.IsPaid;
            frmOpened = true;
            //this.Enabled = _birthday.Date != DateTime.Now.Date;
        }
        #endregion

        private void numCildren_ValueChanged(object sender, EventArgs e)
        {
            _birthday.NumOfChildren = (int)numCildren.Value;
            _birthday.RefreshPaymewnt(false);
        }

        #region Penalties
        private void ckbDirtyOnTheGround_CheckedChanged(object sender, EventArgs e) { PriceRecalculation(); }
        private void ckBUsedScotch_CheckedChanged(object sender, EventArgs e) { PriceRecalculation(); }
        private void ckbFoodInPlaygroung_CheckedChanged(object sender, EventArgs e) { PriceRecalculation(); }

        private void PriceRecalculation()
        {
            var dirtyOnTheGround = ckbDirtyOnTheGround.Checked ? Properties.Settings.Default.Penale_SporcoPerTerra : 0;
            var usedScotch = ckbUsedScotch.Checked ? Properties.Settings.Default.Penale_Scotch : 0;
            var foodInPlaygroung = ckbFoodInPlaygroung.Checked ? Properties.Settings.Default.Penale_CiboNelPlayground : 0;
            var vaule = !_birthday.IsPaid ? amount : 0;
            numAmount.Value = vaule + dirtyOnTheGround + usedScotch + foodInPlaygroung;
            grpPayBirthday.Visible = ckbDirtyOnTheGround.Checked || ckbFoodInPlaygroung.Checked || ckbUsedScotch.Checked || !_birthday.IsPaid;
        }
        #endregion

        private void btnPayPark_Click(object sender, EventArgs e)
        {
            if (numAmount.Value > (decimal)0.0)
            {
                _birthday.SetNewLineForFile(numAmount.Value, false);
                if (_birthday.SaveNormalPayment() && _birthday.RefreshPaymewnt())
                {
                    Utility.GetMessage(string.Format(Utility.msgInsertOk, Utility.Birthday),MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    _birthday.IsPaid = true;
                    grpPayBirthday.Visible = false;
                }
                else Utility.GetMessage(string.Format(Utility.msg_ErrorText, Utility.msgInsertNotOk), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPayParkDark_Click(object sender, EventArgs e)
        {
            if (numAmount.Value > (decimal)0.0)
            {
                _birthday.SetNewLineForFile(numAmount.Value, false);
                if (_birthday.SaveDarkPayment() && _birthday.RefreshPaymewnt())
                {
                    Utility.GetMessage(string.Format(Utility.msgInsertOk, Utility.Birthday), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    _birthday.IsPaid = true;
                    grpPayBirthday.Visible = false;
                }
                else Utility.GetMessage(string.Format(Utility.msg_ErrorText, Utility.msgInsertNotOk), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmBirthday_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmOpened = false;
        }
    }
}
