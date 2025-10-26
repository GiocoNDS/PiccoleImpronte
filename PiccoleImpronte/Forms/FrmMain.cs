using PiccoleImpronte.Classes;
using PiccoleImpronte.UserControls;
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
        private Form _frmUtente, _frmSettings;
        private ucEvent _ucEvent;
        private Birthday _birthday;
        private EntrancesToPlayground _entrancesToPlayground;
        private ClassBase _classBase;
        private string _user, _fileNotes;
        private List<string> _notes;
        private bool _notesChange = false, _notesLoading;

        #region Load and Unload [Ok]
        public FrmMain(string user, Form frm)
        {
            InitializeComponent();
            _user = user;
            _frmUtente = frm;
            _ucEvent = new ucEvent(_user);
            _entrancesToPlayground = new EntrancesToPlayground(_user);
            _classBase = new ClassBase(_user);
            _classBase.MoveAllAccountingOldFiles();
            _fileNotes = Path.Combine(Application.StartupPath, "Notes.txt");
            tmrNotesSave.Start();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            this.Text += $" v. {FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).ProductVersion} [Beta]";
            try { this.BackColor = Utility.GetColorToForms(_user); }
            catch { this.BackColor = Utility.GetColorToDefault(); }
            btnSettings.Enabled = btnOpenFolderFile.Enabled = btnOpenFolderFile.Enabled =
            btnAccountingDark.Visible = Utility.GetIsStaticUser(_user);
            pnlToday.Dock = DockStyle.Fill;
            pnlToday.Controls.Add(_ucEvent);
            lblUser.Text = string.Format(Utility.lblText_lblUser, _user);
            CleaningTabBirthday();
            LoadTypeOfExtraInputOrOutput();
            LoadNotes();
        }

        /// <summary>
        /// Carica le tipologie di Entrate e Uscite nei menù a tendina
        /// </summary>
        private void LoadTypeOfExtraInputOrOutput()
        {
            var outflows = Utility.SplitAndOrdeBy(Properties.Settings.Default.Uscite);
            var revenue = Utility.SplitAndOrdeBy(Properties.Settings.Default.Entrate);
            Utility.ComboBoxItemsAdd(cmbTypeOutflows, outflows);
            Utility.ComboBoxItemsAdd(cmbTypeRevenue, revenue);
        }


        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrNotesSave.Stop();
            _frmUtente.Close();
        }
        #endregion

        #region Birthday [Ok]
        private void radGoldRoom_CheckedChanged(object sender, EventArgs e) { tabPage1.BackColor = Utility.GetColorToRoom(TypeOfPrenotation.GoldRoom); }
        private void radSilverRoom_CheckedChanged(object sender, EventArgs e) { tabPage1.BackColor = Utility.GetColorToRoom(TypeOfPrenotation.SilverRoom); }
        private void radTwoRooms_CheckedChanged(object sender, EventArgs e) { tabPage1.BackColor = Utility.GetColorToRoom(TypeOfPrenotation.TwoRoom); }
        private void radExclusive_CheckedChanged(object sender, EventArgs e) { tabPage1.BackColor = Utility.GetColorToRoom(TypeOfPrenotation.Exclusive); }
        private void chkHoliday_CheckedChanged(object sender, EventArgs e) { chkMorning.Enabled = chkHoliday.Checked; }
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
                    Utility.GetHolidayDayAndIsMorning(chkHoliday.Checked, chkWeekly.Checked, chkMorning.Checked, out bool holidayDay, out bool isMorning);
                    _birthday = new Birthday(holidayDay, isMorning, radGoldRoom.Checked, radSilverRoom.Checked, radTwoRooms.Checked, radExclusive.Checked)
                    {
                        Date = deTDate.Value,
                        FirstName = txtFirstName.Text,
                        LastName = txtLastName.Text,
                        PhoneNumber = txtPhoneNumber.Text,
                        ExtraTime = numExtraTime.Value,
                        CleaningRoom = chkRoomCleaning.Checked,
                    };
                    numBirthdayImport.Value = _birthday.GetCalculationDeposit();
                }
                else Utility.GetMessage(Utility.msgEmptyUserData, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else Utility.GetMessage(Utility.msgCategoryNotSelected, MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                else Utility.GetMessage(Utility.msgAmountIs0, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else Utility.GetMessage(Utility.msgHaventCalculatedAmount, MessageBoxButtons.OK, MessageBoxIcon.Error);

            if (saveOk)
            {
                MessageBox.Show(string.Format(Utility.msgInsertOk, Utility.Birthday), Utility.msgTitle_Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                CleaningTabBirthday();
            }
            else Utility.GetMessage(Utility.FileIsOpened, MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            tabPage1.BackColor = Utility.GetColorToDefault();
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
                else Utility.GetMessage("", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnPayParkDark_Click(object sender, EventArgs e)
        {
            if (Utility.GetMessage(string.Format(Utility.msgWhereAreSure, numAmount.Value), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (ValidateAndSavePlaygroundFee())
                {
                    if (_entrancesToPlayground.SaveDarkPayment())
                    {
                        CleaningPayground();
                    }
                    else Utility.GetMessage("", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                else Utility.GetMessage(Utility.msgCategoryNotSelected, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else Utility.GetMessage(Utility.msgAmountIs0, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        /// <summary>
        /// Pulizia dei campi
        /// </summary>
        private void CleaningPayground()
        {
            MessageBox.Show(string.Format(Utility.msgInsertOk, Utility.PlayGround), Utility.msgTitle_Information, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            radIncrementedWeekly.Checked = radIncrementedHoliday.Checked =
            radPackageWeekly.Checked = radPackageHoliday.Checked = false;
            numAmount.Value = 0;
        }
        #endregion

        #region Camps [Working in Progress]
        #endregion

        #region Extra Input or Output [Ok]
        private void btnInsertOutflows_Click(object sender, EventArgs e) { InsertInOut(cmbTypeOutflows.Text, txtNoteOutflows.Text, numImportOutflows.Value, Utility.Outflows, true); }
        private void btnInsertTypeRevenue_Click(object sender, EventArgs e) { InsertInOut(cmbTypeRevenue.Text, txtNoteRevenue.Text, numImportRevenue.Value, Utility.Revenue, false); }
        /// <summary>
        /// Inserimento del pagamento o entrata nella contabilità
        /// </summary>
        /// <param name="type"></param>
        /// <param name="note"></param>
        /// <param name="amount"></param>
        /// <param name="exit"></param>
        private void InsertInOut(string type, string note, decimal amount, string msg, bool exit)
        {
            if (amount > 0)
            {
                if (!string.IsNullOrEmpty(type))
                {
                    _classBase.SetNewLineForFile(type, note, amount);
                    _classBase.SaveNormalPayment();
                    MessageBox.Show(string.Format(Utility.msgInsertOk, msg), Utility.msgTitle_Information, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else Utility.GetMessage(Utility.msgCategoryNotSelected, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else Utility.GetMessage(Utility.msgAmountIs0, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        #endregion

        #region Notes [Ok]
        private void LoadNotes()
        {
            _notesLoading = true;
            _notes = Utility.ReadFile(_fileNotes);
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
                File.Delete(_fileNotes);
                _notesChange = !Utility.WriteMoreLinesInFile(_fileNotes, _notes, false);
            }
        }
        #endregion

        #region Utility
        private void btnAccounting_Click(object sender, EventArgs e) { Utility.ProcessStart(Utility.ProgramName, _classBase.GetFile()); }
        private void btnAccountingDark_Click(object sender, EventArgs e) { Utility.ProcessStart(Utility.ProgramName, _classBase.GetFile(true)); }
        private void btnOpenFolderFile_Click(object sender, EventArgs e) { Utility.ProcessStart(Utility.FolderName, _classBase.GetFolder()); }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            _frmSettings = new FrmSettings(_user);
            _frmSettings.ShowDialog();
        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            colDiaChengeBackColor.ShowDialog();
            var newColor = colDiaChengeBackColor.Color;
            Utility.SaveUserColorToForms(newColor, _user);
            this.BackColor = newColor;
        }
        #endregion
    }
}
