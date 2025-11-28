using PiccoleImpronte.Events;
using PiccoleImpronte.Events.Birthday;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace PiccoleImpronte
{
    public partial class FrmMain : Form
    {
        private Utility _ut;

        private Form _frmUtente, _frmSettings;
        private ucBirthdayCalendar _ucEvent;
        private BirthdayManager _birthday;
        private PlaygroundEntranceManager _entrancesToPlayground;
        private GenericEntranceOrExit _genericEntranceOrExit;
        private List<string> _notes;
        private bool _notesChange = false, _notesLoading;

        #region Load and Unload [Ok]
        public FrmMain(Utility ut, Form frm)
        {
            InitializeComponent();
            _ut = ut;
            _frmUtente = frm;
            _ucEvent = new ucBirthdayCalendar(_ut);
            _entrancesToPlayground = new PlaygroundEntranceManager(_ut);
            _genericEntranceOrExit = new GenericEntranceOrExit(_ut);
            _genericEntranceOrExit.MoveAllAccountingOldFiles();
            tmrNotesSave.Start();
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
            LoadTypeOfExtraInputOrOutput();
            LoadNotes();
        }

        /// <summary>
        /// Carica le tipologie di Entrate e Uscite nei menù a tendina
        /// </summary>
        private void LoadTypeOfExtraInputOrOutput()
        {
            var outflows = _ut.SplitAndOrdeBy(Properties.Settings.Default.Uscite);
            var revenue = _ut.SplitAndOrdeBy(Properties.Settings.Default.Entrate);
            _ut.ComboBoxItemsAdd(cmbTypeOutflows, outflows);
            _ut.ComboBoxItemsAdd(cmbTypeRevenue, revenue);
        }


        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrNotesSave.Stop();
            _frmUtente.Close();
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
            if (radGoldRoom.Checked || radSilverRoom.Checked || radTwoRooms.Checked || radExclusive.Checked)
            {
                if (!string.IsNullOrEmpty(txtFirstName.Text) && !string.IsNullOrEmpty(txtLastName.Text) && !string.IsNullOrEmpty(txtPhoneNumber.Text))
                {
                    _ut.GetHolidayDayAndIsMorning(deTDate.Value, chkHoliday.Checked, chkWeekly.Checked, chkMorning.Checked, out bool holidayDay, out bool isMorning);
                    _birthday = new BirthdayManager(_ut)
                    {
                        Date = deTDate.Value,
                        FirstName = txtFirstName.Text,
                        LastName = txtLastName.Text,
                        PhoneNumber = txtPhoneNumber.Text,
                        ExtraTime = numExtraTime.Value,
                        CleaningRoom = chkRoomCleaning.Checked,
                    };
                    _birthday.NewBirthday(holidayDay, isMorning, radGoldRoom.Checked, radSilverRoom.Checked, radTwoRooms.Checked, radExclusive.Checked);
                    numBirthdayImport.Value = _birthday.GetCalculationDeposit();
                }
                else _ut.GetMessage(Translate.msgEmptyUserData, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else _ut.GetMessage(Translate.msgCategoryNotSelected, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnPayBirthday_Click(object sender, EventArgs e) { ValidateAndSaveBirthday(false); }
        private void btnPayBirthdayDark_Click(object sender, EventArgs e) { ValidateAndSaveBirthday(true); }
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
                        saveOk &= _birthday.SaveDarkPayment();
                    else
                        saveOk &= _birthday.SaveNormalPayment();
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
        /// <summary>
        /// Pulizia dei campi
        /// </summary>
        private void CleaningTabBirthday()
        {
            txtFirstName.Text = txtLastName.Text = txtPhoneNumber.Text = "";
            numExtraTime.Value = numBirthdayImport.Value = 0;
            radGoldRoom.Checked = radSilverRoom.Checked = radTwoRooms.Checked = radExclusive.Checked =
            chkHoliday.Checked = chkWeekly.Checked = chkRoomCleaning.Checked = false;
            tabPage1.BackColor = _ut.GetColorToDefault();
        }
        #endregion

        #region Entrances on Park [OK]
        private void radIncrementedWeekly_CheckedChanged(object sender, EventArgs e) { GetAmount(TypeOfEntrancesToPlayground.IncrementedWeekly); }
        private void radIncrementedHoliday_CheckedChanged(object sender, EventArgs e) { GetAmount(TypeOfEntrancesToPlayground.IncrementedHoliday); }
        private void radPackageWeekly_CheckedChanged(object sender, EventArgs e) { GetAmount(TypeOfEntrancesToPlayground.PackageWeekly, true); }
        private void radPackageHoliday_CheckedChanged(object sender, EventArgs e) { GetAmount(TypeOfEntrancesToPlayground.PackageHoliday, true); }
        /// <summary>
        /// Calcola l'importo per l'ingresso scelto
        /// </summary>
        /// <param name="typeOfEntrancesToPlayground"></param>
        /// <param name="isPackage"></param>
        private void GetAmount(TypeOfEntrancesToPlayground typeOfEntrancesToPlayground, bool isPackage = false)
        {
            numAmount.Value = _entrancesToPlayground.InsertEntrancesToPlayground(typeOfEntrancesToPlayground, isPackage);
        }

        private void btnPayPark_Click(object sender, EventArgs e)
        {
            if (ValidateAndSavePlaygroundFee())
            {
                if (_entrancesToPlayground.SaveNormalPayment())
                {
                    CleaningPayground();
                }
                else _ut.GetMessage(Translate.empty, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnPayParkDark_Click(object sender, EventArgs e)
        {
            if (_ut.GetMessage(string.Format(Translate.msgWhereAreSure, numAmount.Value), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (ValidateAndSavePlaygroundFee())
                {
                    if (_entrancesToPlayground.SaveDarkPayment())
                    {
                        CleaningPayground();
                    }
                    else _ut.GetMessage(Translate.empty, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        /// <summary>
        /// Verifica la validità dei dati
        /// </summary>
        /// <returns></returns>
        private bool ValidateAndSavePlaygroundFee()
        {
            if (numAmount.Value != 0)
            {
                if (radIncrementedWeekly.Checked || radIncrementedHoliday.Checked || radPackageWeekly.Checked || radPackageHoliday.Checked)
                {
                    _entrancesToPlayground.SetNewLineForFile(numAmount.Value);
                    return true;
                }
                else _ut.GetMessage(Translate.msgCategoryNotSelected, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else _ut.GetMessage(Translate.msgAmountIs0, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        /// <summary>
        /// Pulizia dei campi
        /// </summary>
        private void CleaningPayground()
        {
            _ut.GetMessage(string.Format(Translate.msgInsertOk, Translate.PlayGround), MessageBoxButtons.OK, MessageBoxIcon.Information);
            radIncrementedWeekly.Checked = radIncrementedHoliday.Checked =
            radPackageWeekly.Checked = radPackageHoliday.Checked = false;
            numAmount.Value = 0;
        }
        #endregion

        #region Camps [Working in Progress]
        #endregion

        #region Extra Input or Output [Ok]
        private void btnInsertOutflows_Click(object sender, EventArgs e) { NewEntranceOrExit(cmbTypeOutflows.Text, txtNoteOutflows.Text, numImportOutflows.Value, Translate.Exit, true); }
        private void btnInsertTypeRevenue_Click(object sender, EventArgs e) { NewEntranceOrExit(cmbTypeRevenue.Text, txtNoteRevenue.Text, numImportRevenue.Value, Translate.Entrance, false); }
        /// <summary>
        /// Inserimento del pagamento o entrata nella contabilità
        /// </summary>
        /// <param name="type"></param>
        /// <param name="note"></param>
        /// <param name="amount"></param>
        /// <param name="isExit"></param>
        private void NewEntranceOrExit(string type, string note, decimal amount, string msg, bool isExit)
        {
            if (amount > 0)
            {
                if (!string.IsNullOrEmpty(type))
                {
                    _genericEntranceOrExit.SetNewLineForFile(type, note, amount, isExit);
                    _genericEntranceOrExit.SaveNormalPayment();
                    MessageBox.Show(string.Format(Translate.msgInsertOk, msg), Translate.msgTitle_Information, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else _ut.GetMessage(Translate.msgCategoryNotSelected, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else _ut.GetMessage(Translate.msgAmountIs0, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        #endregion

        #region Notes [Ok]
        private void LoadNotes()
        {
            _notesLoading = true;
            _notes = _ut.ReadFile(_ut.fileNotes);
            foreach (var note in _notes)
            {
                txtGeneralNotes.Text += $"{note}{Environment.NewLine}";
            }
            _notesLoading = false;
        }

        private void txtGeneralNotes_TextChanged(object sender, EventArgs e)
        {
            if (!_notesLoading)
            {
                var notes = new List<string>(txtGeneralNotes.Lines);
                if (!_notes.SequenceEqual(notes))
                {
                    _notes = notes;
                    _notesChange = true;
                }
            }
        }

        private void tmrNotesSave_Tick(object sender, EventArgs e)
        {
            if (_notesChange)
            {
                File.Delete(_ut.fileNotes);
                _notesChange = !_ut.WriteMoreLinesInFile(_ut.fileNotes, _notes, false);
            }
        }
        #endregion

        #region Utility
        private void btnAccounting_Click(object sender, EventArgs e) { _ut.ProcessStart(Translate.ProgramName, _ut.dirAccounting); }
        private void btnAccountingDark_Click(object sender, EventArgs e) { _ut.ProcessStart(Translate.ProgramName, _ut.fileAccountingDark); }
        private void btnOpenFolderFile_Click(object sender, EventArgs e) { _ut.ProcessStart(Translate.FolderName, _ut.dirAccounting); }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            _frmSettings = new FrmSettings(_ut);
            _frmSettings.ShowDialog();
        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            colDiaChengeBackColor.ShowDialog();
            var newColor = colDiaChengeBackColor.Color;
            _ut.SaveUserColorToForms(newColor, _ut.user);
            this.BackColor = newColor;
        }
        #endregion
    }
}
