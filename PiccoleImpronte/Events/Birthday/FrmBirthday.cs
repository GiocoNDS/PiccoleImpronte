using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PiccoleImpronte.Events.Birthday
{
    public partial class FrmBirthday : Form
    {
        private Utility _ut;
        private List<BirthdayManager> _birthday;
        private int _birthdaySeleceted = 0;
        private ucBirthday ucBirthday;
        public bool frmOpened;

        #region Load Form
        public FrmBirthday(Utility ut, List<BirthdayManager> birthday)
        {
            InitializeComponent();
            _ut = ut;
            frmOpened = true;
            _birthday = birthday;
            btnBefore.Visible = btnNext.Visible = false;
            ucBirthday = new ucBirthday(_ut, _birthday[_birthdaySeleceted].NumMaxChildren);
            ucBirthday.Dock = DockStyle.Fill;
            pnlBirthday.Controls.Add(ucBirthday);
            ChangeBirthdayToShow();
        }
        #endregion

        #region Private
        // Spostamento al compleanno successivo
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_birthdaySeleceted + 1 <= _birthday.Count)
            {
                _birthdaySeleceted++;
                ChangeBirthdayToShow();
            }
        }
        // Spostamento al compleanno precendete
        private void btnBefore_Click(object sender, EventArgs e)
        {
            if (_birthdaySeleceted - 1 >= 0)
            {
                _birthdaySeleceted--;
                ChangeBirthdayToShow();
            }
        }

        // Cambia i dati del compleanno
        private void ChangeBirthdayToShow()
        {
            this.Text = $"{_birthday[_birthdaySeleceted].FirstName} {_birthday[_birthdaySeleceted].LastName}";
            this.BackColor = _ut.GetColorToRoom(_birthday[_birthdaySeleceted].TypeOfPrenotation);
            btnNext.Visible = _birthday.Count > 0 && _birthdaySeleceted < _birthday.Count-1;
            btnBefore.Visible = _birthdaySeleceted > 0;
            ucBirthday.LoadData(_birthday[_birthdaySeleceted]);
        }

        private void FrmBirthday_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmOpened = false;
        }
        #endregion

        #region Public
        #endregion
    }
}
