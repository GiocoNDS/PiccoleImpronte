using System;
using System.Drawing;
using System.Windows.Forms;

namespace PiccoleImpronte
{
    public partial class FrmLogIn : Form
    {
        private Utility _ut = new Utility();

        #region Constructor
        public FrmLogIn()
        {
            InitializeComponent();
            this.BackColor = Color.FromName(Properties.Settings.Default.FormBackColorDefault);
            var users = _ut.SplitAndOrdeBy(Properties.Settings.Default.Utenti);
            _ut.ComboBoxItemsAdd(cmbUser, users);
        }
        #endregion

        #region Private
        private void cmbUser_TextChanged(object sender, EventArgs e)
        {
            try { this.BackColor = _ut.GetColorToForms(cmbUser.Text); }
            catch { this.BackColor = _ut.GetColorToDefault(); }
        }

        private void btnLogin_Click(object sender, EventArgs e) { Login(); }
        private void cmbUser_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { Login(); } }

        private void Login()
        {
            if (!cmbUser.Items.Contains(cmbUser.Text))
                _ut.GetMessage(string.Format(Translate.msgUserWrong, cmbUser.Text), MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                _ut.user = cmbUser.Text;
                FrmMain frm = new FrmMain(_ut, this);
                this.Hide();
                frm.Show();
            }
        }
        #endregion
    }
}
