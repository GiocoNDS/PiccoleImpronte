using System;
using System.Windows.Forms;

namespace PiccoleImpronte
{
    public partial class FrmSettings : Form
    {
        private Utility _ut;

        #region Constructor
        public FrmSettings(Utility ut)
        {
            InitializeComponent();
            _ut = ut;
            this.BackColor = _ut.GetColorToForms(_ut.user);
            tabBtdGold.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.GoldRoom);
            tabBtdSilver.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.SilverRoom);
            tabBtdTwoRooms.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.TwoRoom);
            tabExclusive.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.Exclusive);
        }
        #endregion

        #region Private
        private void FrmSettings_Load(object sender, EventArgs e)
        {
            var users = _ut.SplitAndOrdeBy(Properties.Settings.Default.Utenti);
            var outflows = _ut.SplitAndOrdeBy(Properties.Settings.Default.Uscite);
            var revenue = _ut.SplitAndOrdeBy(Properties.Settings.Default.Entrate);
            _ut.ComboBoxItemsAdd(cmbUser, users);
            _ut.ComboBoxItemsAdd(cmbTypeOutflows, outflows);
            _ut.ComboBoxItemsAdd(cmbTypeRevenue, revenue);
            LoadBirthday();
        }

        #region User
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            cmbUser.Items.Add(cmbUser.Text);
            SaveUser();
        }

        private void btnRemuveUser_Click(object sender, EventArgs e)
        {
            if (_ut.GetIsStaticUser(cmbUser.Text))
            {
                _ut.GetMessage(string.Format(Translate.msgStaticUser, cmbUser.Text), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                cmbUser.Items.Remove(cmbUser.Text);
                SaveUser();
            }
        }

        private void SaveUser()
        {
            Properties.Settings.Default.Utenti = GetStringForSettings(cmbUser);
            Properties.Settings.Default.Save();
        }
        #endregion

        #region Type Outflows
        private void btnAddTypeOutflows_Click(object sender, EventArgs e)
        {
            cmbTypeOutflows.Items.Add(cmbTypeOutflows.Text);
            SaveTypeOutflows();
        }

        private void btnRemuveTypeOutflows_Click(object sender, EventArgs e)
        {
            cmbTypeOutflows.Items.Remove(cmbTypeOutflows.Text);
            SaveTypeOutflows();
        }

        private void SaveTypeOutflows()
        {
            Properties.Settings.Default.Uscite = GetStringForSettings(cmbTypeOutflows);
            Properties.Settings.Default.Save();
        }
        #endregion

        #region Type Revenue
        private void btnAddTypeRevenue_Click(object sender, EventArgs e)
        {
            cmbUser.Items.Add(cmbUser.Text);
            SaveTypeRevenue();
        }

        private void btnRemuveTypeRevenue_Click(object sender, EventArgs e)
        {
            cmbUser.Items.Remove(cmbUser.Text);
            SaveTypeRevenue();
        }

        private void SaveTypeRevenue()
        {
            Properties.Settings.Default.Entrate = GetStringForSettings(cmbTypeRevenue);
            Properties.Settings.Default.Save();
        }
        #endregion

        private string GetStringForSettings(ComboBox cmb)
        {
            string str = "";
            foreach (var item in cmb.Items)
            {
                str += $"{item.ToString()};";
            }
            return str.Substring(0, str.Length - 1);
        }

        #region Birthday
        private void LoadBirthday()
        {
            //Gold
            numGoldWeekly.Value = Properties.Settings.Default.Compleanno_SalaOro_Settimanale;
            numGoldWeeklyDeposit.Value = Properties.Settings.Default.Caparra_SalaOro_Settimanale;
            numGoldWeeklyExtraTime.Value = Properties.Settings.Default.TempoExtra_SalaOro_Settimanele;
            numGoldHoliday.Value = Properties.Settings.Default.Compleanno_SalaOro_Festivo;
            numGoldHolidayDeposit.Value = Properties.Settings.Default.Caparra_SalaOro_Festivo;
            numGoldHolidayExtraTime.Value = Properties.Settings.Default.TempoExtra_SalaOro_Festivo;
            //Silver
            numSilverWeekly.Value = Properties.Settings.Default.Compleanno_SalaArgento_Settimanale;
            numSilverWeeklyDeposit.Value = Properties.Settings.Default.Caparra_SalaArgento_Settimanale;
            numGoldWeeklyExtraTime.Value = Properties.Settings.Default.TempoExtra_SalaArgento_Settimanale;
            numSilverHoliday.Value = Properties.Settings.Default.Compleanno_SalaArgento_Festivo;
            numSilverHolidayDeposit.Value = Properties.Settings.Default.Caparra_SalaArgento_Festivo;
            numGoldHolidayExtraTime.Value = Properties.Settings.Default.TempoExtra_SalaOro_Festivo;
            //2 Sale
            numTwoRoomWeekly.Value = Properties.Settings.Default.Compleanno_DueSale_Settimanale;
            numTwoRoomWeeklyDeposit.Value = Properties.Settings.Default.Caparra_DueSale_Settimanale;
            numGoldWeeklyExtraTime.Value = Properties.Settings.Default.TempoExtra_DueSale_Settimanele;
            numTwoRoomHoliday.Value = Properties.Settings.Default.Compleanno_DueSale_Festivo;
            numTwoRoomHolidayDeposit.Value = Properties.Settings.Default.Caparra_DueSale_Festivo;
            numGoldHolidayExtraTime.Value = Properties.Settings.Default.TempoExtra_DueSale_Festivo;
            //Esclusiva
            numExclusiveHoliday.Value = Properties.Settings.Default.Compleanno_Esclusiva;
            numExclusiveHolidaydeposit.Value = Properties.Settings.Default.Caparra_Esclusiva;
            //Extra
            numRoomCleaning.Value = Properties.Settings.Default.Compleanno_PuliziaSala;
            numDirtyOnTheGround.Value = Properties.Settings.Default.Penale_SporcoPerTerra;
            numUsedScotch.Value = Properties.Settings.Default.Penale_Scotch;
            numFoodInPlaygroung.Value = Properties.Settings.Default.Penale_CiboNelPlayground;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Gold
            Properties.Settings.Default.Compleanno_SalaOro_Settimanale = numGoldWeekly.Value;
            Properties.Settings.Default.Caparra_SalaOro_Settimanale = numGoldWeeklyDeposit.Value;
            Properties.Settings.Default.TempoExtra_SalaOro_Settimanele = numGoldWeeklyExtraTime.Value;
            Properties.Settings.Default.Compleanno_SalaOro_Festivo = numGoldHoliday.Value;
            Properties.Settings.Default.Caparra_SalaOro_Festivo = numGoldHolidayDeposit.Value;
            Properties.Settings.Default.TempoExtra_SalaOro_Festivo = numGoldHolidayExtraTime.Value;
            //Silver
            Properties.Settings.Default.Compleanno_SalaArgento_Settimanale = numSilverWeekly.Value;
            Properties.Settings.Default.Caparra_SalaArgento_Settimanale = numSilverWeeklyDeposit.Value;
            Properties.Settings.Default.TempoExtra_SalaArgento_Settimanale = numGoldWeeklyExtraTime.Value;
            Properties.Settings.Default.Compleanno_SalaArgento_Festivo = numSilverHoliday.Value;
            Properties.Settings.Default.Caparra_SalaArgento_Festivo = numSilverHolidayDeposit.Value;
            Properties.Settings.Default.TempoExtra_SalaOro_Festivo = numGoldHolidayExtraTime.Value;
            //2 Sale
            Properties.Settings.Default.Compleanno_DueSale_Settimanale = numTwoRoomWeekly.Value;
            Properties.Settings.Default.Caparra_DueSale_Settimanale = numTwoRoomWeeklyDeposit.Value;
            Properties.Settings.Default.TempoExtra_DueSale_Settimanele = numGoldWeeklyExtraTime.Value;
            Properties.Settings.Default.Compleanno_DueSale_Festivo = numTwoRoomHoliday.Value;
            Properties.Settings.Default.Caparra_DueSale_Festivo = numTwoRoomHolidayDeposit.Value;
            Properties.Settings.Default.TempoExtra_DueSale_Festivo = numGoldHolidayExtraTime.Value;
            //Esclusiva
            Properties.Settings.Default.Compleanno_Esclusiva = numExclusiveHoliday.Value;
            Properties.Settings.Default.Caparra_Esclusiva = numExclusiveHolidaydeposit.Value;
            //Extra
            Properties.Settings.Default.Compleanno_PuliziaSala = numRoomCleaning.Value;
            Properties.Settings.Default.Penale_SporcoPerTerra = numDirtyOnTheGround.Value;
            Properties.Settings.Default.Penale_Scotch = numUsedScotch.Value;
            Properties.Settings.Default.Penale_CiboNelPlayground = numFoodInPlaygroung.Value;

            Properties.Settings.Default.Save();
        }
        #endregion
        #endregion
    }
}
