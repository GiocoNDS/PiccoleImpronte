using PiccoleImpronte.Classes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PiccoleImpronte
{
    public partial class FrmLogIn : Form
    {
        #region Load
        public FrmLogIn()
        {
            InitializeComponent();
            this.BackColor = Color.FromName(Properties.Settings.Default.FormBackColorDefault);
        }

        private void FrmUtente_Load(object sender, EventArgs e)
        {
            var users = Utility.SplitAndOrdeBy(Properties.Settings.Default.Utenti);
            Utility.ComboBoxItemsAdd(cmbUser, users);
        }
        #endregion

        private void cmbUser_TextChanged(object sender, EventArgs e)
        {
            try   
            {
                this.BackColor = Utility.GetColorToForms(cmbUser.Text); 
            }
            catch 
            {

                this.BackColor = Utility.GetColorToDefault(); 
            }
        }

        #region LogIn
        private void btnLogin_Click(object sender, EventArgs e) { Login(); }
        private void cmbUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Login();
            }
        }

        private void Login()
        {
            if (cmbUser.Text == "" || !cmbUser.Items.Contains(cmbUser.Text))
                Utility.GetMessage(string.Format(Utility.msgUserWrong, cmbUser.Text), MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                FrmMain frm = new FrmMain(cmbUser.Text, this);
                this.Hide();
                frm.Show();
            }
        }
        #endregion
    }
}
