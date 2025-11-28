using PiccoleImpronte.Camps;
using PiccoleImpronte.Events;
using PiccoleImpronte.Events.Birthday;
using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;

namespace PiccoleImpronte
{
    public partial class FrmMain : Form
    {
        private Form _frmUtente, _frmSettings, _frmConfigurationWinter;
        private ucBirthdayCalendar _ucEvent;
        private Utility _ut;
        private NoteManager _notes;
        private BirthdayManager _birthday;
        private PlaygroundEntranceManager _entrancesToPlayground;
        private GenericEntranceOrExit _genericEntranceOrExit;
        private Camp _campWinter = new Camp(TypeOfCamps.Winter);

        #region Constructor
        public FrmMain(Utility ut, Form frm)
        {
            InitializeComponent();
            _ut = ut;
            _frmUtente = frm;
            _frmConfigurationWinter = new frmConfiguration(TypeOfCamps.Winter);
            _notes = new NoteManager(_ut, txtGeneralNotes);
            _ucEvent = new ucBirthdayCalendar(_ut);
            _birthday = new BirthdayManager(_ut);
            _entrancesToPlayground = new PlaygroundEntranceManager(_ut);
            _genericEntranceOrExit = new GenericEntranceOrExit(_ut);
            _genericEntranceOrExit.MoveAllAccountingOldFiles();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            this.Text += $" v. {FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).ProductVersion} [Beta]";
            try { this.BackColor = _ut.GetColorToForms(_ut.user); }
            catch { this.BackColor = _ut.GetColorToDefault(); }
            btnSettings.Enabled = btnOpenFolderFile.Enabled = btnOpenFolderFile.Enabled =
            btnAccountingDark.Visible = _ut.GetIsStaticUser(_ut.user);
            pnlToday.Dock = DockStyle.Fill;
            pnlToday.Controls.Add(_ucEvent);
            lblUser.Text = string.Format(Translate.lblText_lblUser, _ut.user);
            CleaningTabBirthday();
            _genericEntranceOrExit.LoadTypeOfExtraInputOrOutput(cmbTypeOutflows, cmbTypeRevenue);
        }
        #endregion

        #region Birthday [Ok]
        private void radGoldRoom_CheckedChanged(object sender, EventArgs e) { tabPage1.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.GoldRoom); }
        private void radSilverRoom_CheckedChanged(object sender, EventArgs e) { tabPage1.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.SilverRoom); }
        private void radTwoRooms_CheckedChanged(object sender, EventArgs e) { tabPage1.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.TwoRoom); }
        private void radExclusive_CheckedChanged(object sender, EventArgs e) { tabPage1.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.Exclusive); }
        private void chkHoliday_CheckedChanged(object sender, EventArgs e) { chkMorning.Checked = chkHoliday.Checked; }
        private void chkExtraTime_CheckedChanged(object sender, EventArgs e)
        {
            numExtraTime.Enabled = chkExtraTime.Checked;
            if (!chkExtraTime.Checked)
            {
                numExtraTime.Value = (decimal)0.0;
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            var validateOk = _birthday.ValidateAndSave(radGoldRoom.Checked, radSilverRoom.Checked, radTwoRooms.Checked, radExclusive.Checked,
                                                        txtFirstName.Text, txtLastName.Text, txtPhoneNumber.Text);
            if (validateOk)
            {
                numBirthdayImport.Value = _birthday.NewBirthday(deTDate.Value, txtFirstName.Text, txtLastName.Text, txtPhoneNumber.Text, numExtraTime.Value, 
                                                            chkRoomCleaning.Checked, chkHoliday.Checked, chkWeekly.Checked, chkMorning.Checked, 
                                                            radGoldRoom.Checked, radSilverRoom.Checked, radTwoRooms.Checked, radExclusive.Checked);
            }
        }

        private void btnPayBirthday_Click(object sender, EventArgs e)       { ValidateAndSaveBirthday(false); }
        private void btnPayBirthdayDark_Click(object sender, EventArgs e)   { ValidateAndSaveBirthday(true);  }
        private bool ValidateAndSaveBirthday(bool isInDark)
        {
            var saveOk = false;
            if (_birthday != null)
            {
                _birthday.SetNewLineForFile(numBirthdayImport.Value);
                if (numBirthdayImport.Value != 0)
                {
                    saveOk = _birthday.SaveBirthday(numBirthdayImport.Value);
                    if (isInDark)
                        saveOk &= _birthday.NewDarkPayment();
                    else
                        saveOk &= _birthday.NewNormalPayment();
                }
                else _ut.GetMessage(Translate.msgAmountIs0, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else _ut.GetMessage(Translate.msgHaventCalculatedAmount, MessageBoxButtons.OK, MessageBoxIcon.Error);

            if (saveOk)
            {
                _ut.GetMessage(string.Format(Translate.msgInsertOk, Translate.Birthday), MessageBoxButtons.OK, MessageBoxIcon.Information);
                CleaningTabBirthday();
            }
            else _ut.GetMessage(Translate.FileIsOpened, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return saveOk;
        }

        // Pulizia dei campi
        private void CleaningTabBirthday()
        {
            txtFirstName.Text = txtLastName.Text = txtPhoneNumber.Text = "";
            numExtraTime.Value = numBirthdayImport.Value = 0;
            radGoldRoom.Checked = radSilverRoom.Checked = radTwoRooms.Checked = radExclusive.Checked =
            chkHoliday.Checked = chkWeekly.Checked = chkRoomCleaning.Checked = false;
            tabPage1.BackColor = _ut.GetColorToDefault();
        }
        #endregion

        #region Entrances to Playground
        private void radIncrementedWeekly_CheckedChanged(object sender, EventArgs e) { numAmount.Value = _entrancesToPlayground.GetAmountToEntrancesToPlayground(false); }
        private void radIncrementedHoliday_CheckedChanged(object sender, EventArgs e) { numAmount.Value = _entrancesToPlayground.GetAmountToEntrancesToPlayground(true); }
        private void radPackageWeekly_CheckedChanged(object sender, EventArgs e) { numAmount.Value = _entrancesToPlayground.GetAmountToEntrancesToPlayground(false, true); }
        private void radPackageHoliday_CheckedChanged(object sender, EventArgs e) { numAmount.Value = _entrancesToPlayground.GetAmountToEntrancesToPlayground(true, true); }

        // Pagamento regolare del Parco giochi
        private void btnPayPark_Click(object sender, EventArgs e)
        {
            if (_entrancesToPlayground.NewPaymentToPlayground(numAmount.Value, radIncrementedWeekly.Checked, radIncrementedHoliday.Checked,
                                                            radPackageWeekly.Checked, radPackageHoliday.Checked))
            {
                CleaningPayground();
            }
        }

        // Pagamento a nero del Parco giochi
        private void btnPayParkDark_Click(object sender, EventArgs e)
        {
            if (_entrancesToPlayground.NewPaymentToPlayground(numAmount.Value, radIncrementedWeekly.Checked, radIncrementedHoliday.Checked,
                                                        radPackageWeekly.Checked, radPackageHoliday.Checked, true))
            {
                CleaningPayground();
            }
        }

        // Pulizia dei campi
        private void CleaningPayground()
        {
            _ut.GetMessage(string.Format(Translate.msgInsertOk, Translate.PlayGround), MessageBoxButtons.OK, MessageBoxIcon.Information);
            radIncrementedWeekly.Checked = radIncrementedHoliday.Checked =
            radPackageWeekly.Checked = radPackageHoliday.Checked = false;
            numAmount.Value = 0;
        }
        #endregion

        #region Camps [Working in Progress]
        private void btnConfiguration_Click(object sender, EventArgs e)
        {
            _frmConfigurationWinter.ShowDialog();
            _frmConfigurationWinter = new frmConfiguration(TypeOfCamps.Winter);
        }

        private void btnInserChild_Click(object sender, EventArgs e)
        {
            //frmInsertChild _frmInsertChild = new frmInsertChild(TypeOfCamps.Winter);
            //_frmInsertChild.ShowDialog();
        }

        private void btnSupport_Click(object sender, EventArgs e)
        {

        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadConfigurationWinter();
        }

        private void LoadConfigurationWinter()
        {
            _campWinter.ReadFiles();
            pnlWinter.Controls.Add(_campWinter.GenerateCampTable());
        }
        #endregion

        #region Generic Entrance or Exit
        private void btnInsertOutflows_Click(object sender, EventArgs e) { _genericEntranceOrExit.NewEntranceOrExit(cmbTypeOutflows.Text, txtNoteOutflows.Text, numImportOutflows.Value, Translate.Exit, true); }
        private void btnInsertTypeRevenue_Click(object sender, EventArgs e) { _genericEntranceOrExit.NewEntranceOrExit(cmbTypeRevenue.Text, txtNoteRevenue.Text, numImportRevenue.Value, Translate.Entrance, false); }
        #endregion

        #region Utility
        private void btnAccounting_Click(object sender, EventArgs e) { _ut.ProcessStart(Translate.ProgramName, _ut.dirAccounting); }
        private void btnAccountingDark_Click(object sender, EventArgs e) { _ut.ProcessStart(Translate.ProgramName, _ut.fileAccountingDark); }
        private void btnOpenFolderFile_Click(object sender, EventArgs e) { _ut.ProcessStart(Translate.FolderName, _ut.dirAccounting); }
        private void btnChangeColor_Click(object sender, EventArgs e) { this.BackColor = _ut.ChangeColorForUser(); }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            _frmSettings = new FrmSettings(_ut);
            _frmSettings.ShowDialog();
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            _notes.TimerStop();
            _frmUtente.Close();
        }
        #endregion
    }
}
