using System;
using System.Windows.Forms;

namespace PiccoleImpronte.Events.Birthday
{
    public partial class ucBirthday : UserControl
    {
        private Utility _ut;
        private BirthdayManager _birthday;
        private decimal amount;
        private bool _loadUc = true;

        #region Constructor
        public ucBirthday(Utility ut, int numMaxChildren)
        {
            InitializeComponent();
            _ut = ut;
            numCildren.Minimum = numCildren.Value = 0;
            numCildren.Maximum = numMaxChildren;
            _loadUc = false;
        }
        #endregion

        #region Private
        private void numCildren_ValueChanged(object sender, EventArgs e)
        {
            if (!_loadUc)
            {
                _birthday.NumOfChildren = (int)numCildren.Value;
                _birthday.RefreshPaymewnt(false);
            }
        }

        #region Penalties
        private void ckbDirtyOnTheGround_CheckedChanged(object sender, EventArgs e) { PriceRecalculation(); }
        private void ckbUsedScotch_CheckedChanged(object sender, EventArgs e) { PriceRecalculation(); }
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
                    _ut.GetMessage(string.Format(Translate.msgInsertOk, Translate.Birthday), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _birthday.IsPaid = true;
                    grpPayBirthday.Visible = false;
                }
                else _ut.GetMessage(string.Format(Translate.msg_ErrorText, Translate.msgInsertNotOk), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnPayParkDark_Click(object sender, EventArgs e)
        {
            if (numAmount.Value > (decimal)0.0)
            {
                _birthday.SetNewLineForFile(numAmount.Value, false);
                if (_birthday.SaveDarkPayment() && _birthday.RefreshPaymewnt())
                {
                    _ut.GetMessage(string.Format(Translate.msgInsertOk, Translate.Birthday), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _birthday.IsPaid = true;
                    grpPayBirthday.Visible = false;
                }
                else _ut.GetMessage(string.Format(Translate.msg_ErrorText, Translate.msgInsertNotOk), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion

        #region Public
        public void LoadData(BirthdayManager birthday)
        {
            _birthday = birthday;
            numCildren.Value = _birthday.NumOfChildren;
            this.Text = $"{_birthday.FirstName} {_birthday.LastName}";
            this.BackColor = _ut.GetColorToRoom(_birthday.TypeOfPrenotation);
            string extra1 = _birthday.CleaningRoom ? Translate.ExtraCleaning : "";
            string extra2 = _birthday.ExtraTime > (decimal)0.0 ? Translate.ExtraTime : "";
            lblBillingData.Text = string.Format(Translate.frmLayout, _birthday.FirstName, _birthday.LastName, _birthday.PhoneNumber, extra1, extra2);
            numAmount.Value = amount = _birthday.GetCalculationPayment() - _birthday.Deposit;
            grpPayBirthday.Visible = amount > 0 && !_birthday.IsPaid;
        }
        #endregion
    }
}
