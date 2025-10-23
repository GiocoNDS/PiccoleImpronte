using PiccoleImpronte.Classes;
using PiccoleImpronte.Forms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PiccoleImpronte.UserControls
{
    public partial class ucEvent : UserControl
    {
        private string _user;
        private List<Birthday> _golds;
        private List<Birthday> _silvers;
        private List<Birthday> _multys;
        private FrmBirthday frmGoldAM, frmSilverAM, frmMultyAM, frmGoldPM, frmSilverPM, frmMultyPM;
        private Color _selecetedEvent;

        public ucEvent(string user)
        {
            InitializeComponent();
            _user = user;
            _selecetedEvent = Utility.GetColorToDefault();
            tmrRefresh.Start();
        }

        #region Slection Date and show the Birthday
        private void ucEvent_Load(object sender, EventArgs e) { LoadEventData(); }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { LoadEventData(); }

        private void LoadEventData()
        {
            var auxBirthday = new Birthday(_user);
            var birthdays = auxBirthday.ReadDataForDate(detBirthday.Value, _user);
            Cleaning();
            if (birthdays.Any())
            {
                foreach (var birthday in birthdays)
                {
                    switch (birthday.TypeOfPrenotation)
                    {
                        case TypeOfPrenotation.GoldRoom:
                            {
                                _golds.Add(birthday);
                                if (birthday.HourToStart == TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo))
                                    btnChangeData(btnEventGoldAM, birthday, Utility.GetColorToRoom(birthday.TypeOfPrenotation));
                                else
                                    btnChangeData(btnEventGoldPM, birthday, Utility.GetColorToRoom(birthday.TypeOfPrenotation));
                            }
                            break;

                        case TypeOfPrenotation.SilverRoom:
                            {
                                _silvers.Add(birthday);
                                if (birthday.HourToStart == TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo))
                                    btnChangeData(btnEventSilverAM, birthday, Utility.GetColorToRoom(birthday.TypeOfPrenotation));
                                else
                                    btnChangeData(btnEventSilverPM, birthday, Utility.GetColorToRoom(birthday.TypeOfPrenotation));
                            }
                            break;

                        case TypeOfPrenotation.TwoRoom:
                        case TypeOfPrenotation.Exclusive:
                            {
                                _multys.Add(birthday);
                                if (birthday.HourToStart == TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo))
                                    btnChangeData(btnEventMultyAM, birthday, Utility.GetColorToRoom(birthday.TypeOfPrenotation));
                                else
                                    btnChangeData(btnEventMultyPM, birthday, Utility.GetColorToRoom(birthday.TypeOfPrenotation));
                            }
                            break;
                    }
                }
            }
        }
        private void btnChangeData(Button btn, Birthday brt, Color c)
        {
            btn.Visible = true;
            btn.Text = $"{brt.FirstName} {brt.PhoneNumber}";
            btn.BackColor = c;
        }
        #endregion

        private void Cleaning()
        {
            if (frmGoldAM != null) { frmGoldAM.Close(); }
            if (frmSilverAM != null) { frmSilverAM.Close(); }
            if (frmMultyAM != null) { frmMultyAM.Close(); }
            if (frmGoldPM != null) { frmGoldPM.Close(); }
            if (frmSilverPM != null) { frmSilverPM.Close(); }
            if (frmMultyPM != null) { frmMultyPM.Close(); }

            _golds = new List<Birthday>();
            _silvers = new List<Birthday>();
            _multys = new List<Birthday>();

            btnEventGoldAM.Text = btnEventGoldPM.Text =
            btnEventSilverAM.Text = btnEventSilverPM.Text =
            btnEventMultyAM.Text = btnEventMultyPM.Text = "";

            btnEventGoldAM.Visible = btnEventGoldPM.Visible =
            btnEventSilverAM.Visible = btnEventSilverPM.Visible =
            btnEventMultyAM.Visible = btnEventMultyPM.Visible = false;
        }

        #region More Info for Birthday
        private void btnEventGoldAM_Click(object sender, EventArgs e)
        {
            if (_golds.Any())
            {
                var gold = _golds.FirstOrDefault(x => x.HourToStart == TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo));
                if (gold != null && (frmGoldAM is null || !frmGoldAM.frmOpened))
                {
                    frmGoldAM = new FrmBirthday(gold);
                    frmGoldAM.Show();
                    btnEventGoldAM.BackColor = _selecetedEvent;
                }
            }
        }
        private void btnEventGoldPM_Click(object sender, EventArgs e)
        {
            if (_golds.Any())
            {
                var gold = _golds.FirstOrDefault(x => x.HourToStart != TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo));
                if (gold != null && (frmGoldPM is null || !frmGoldPM.frmOpened))
                {
                    frmGoldPM = new FrmBirthday(gold);
                    frmGoldPM.Show();
                    btnEventGoldPM.BackColor = _selecetedEvent;
                }
            }
        }

        private void btnEventSilverAM_Click(object sender, EventArgs e)
        {
            if (_silvers.Any())
            {
                var silver = _silvers.FirstOrDefault(x => x.HourToStart == TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo));
                if (silver != null && (frmSilverAM is null && !frmSilverAM.frmOpened))
                {
                    frmSilverAM = new FrmBirthday(silver);
                    frmSilverAM.Show();
                    btnEventSilverAM.BackColor = _selecetedEvent;
                }
            }
        }
        private void btnEventSilverPM_Click(object sender, EventArgs e)
        {
            if (_silvers.Any())
            {
                var silver = _silvers.FirstOrDefault(x => x.HourToStart != TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo));
                if (silver != null && (frmSilverPM is null || !frmSilverPM.frmOpened))
                {
                    frmSilverPM = new FrmBirthday(silver);
                    frmSilverPM.Show();
                    btnEventSilverPM.BackColor = _selecetedEvent;
                }
            }
        }

        private void btnEventMultyAM_Click(object sender, EventArgs e)
        {
            if (_multys.Any())
            {
                var _multy = _multys.FirstOrDefault(x => x.HourToStart == TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo));
                if (_multy != null && (frmMultyAM is null || !frmMultyAM.frmOpened))
                {
                    frmMultyAM = new FrmBirthday(_multy);
                    frmMultyAM.Show();
                    btnEventMultyAM.BackColor = _selecetedEvent;
                }
            }
        }
        private void btnEventMultyPM_Click(object sender, EventArgs e)
        {
            if (_multys.Any())
            {
                var _multy = _multys.FirstOrDefault(x => x.HourToStart != TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo));
                if (_multy != null && (frmMultyPM is null || !frmMultyPM.frmOpened))
                {
                    frmMultyPM = new FrmBirthday(_multy);
                    frmMultyPM.Show();
                    btnEventMultyPM.BackColor = _selecetedEvent;
                }
            }
        }
        #endregion

        #region Number of Children
        private void tmrRefresh_Tick(object sender, EventArgs e)
        {
            var isAfterNoon = Utility.GetIsAfterNoon();
            var num = GetNumberOfCildren(_golds, isAfterNoon);
            num += GetNumberOfCildren(_silvers, isAfterNoon);
            num += GetNumberOfCildren(_multys, isAfterNoon);
            lblAssignedEntrances.Text = string.Format(Utility.ucEventNumOfChildren, (Properties.Settings.Default.Compleanno_Bambini - num));

            if (frmGoldAM is null || !frmGoldAM.frmOpened)
                btnEventGoldAM.BackColor = Utility.GetColorToRoom(TypeOfPrenotation.GoldRoom);
            if (frmGoldPM is null || !frmGoldPM.frmOpened)
                btnEventGoldPM.BackColor = Utility.GetColorToRoom(TypeOfPrenotation.GoldRoom);

            if (frmSilverAM is null || !frmSilverAM.frmOpened)
                btnEventSilverAM.BackColor = Utility.GetColorToRoom(TypeOfPrenotation.SilverRoom);
            if (frmSilverPM is null || !frmSilverPM.frmOpened)
                btnEventSilverPM.BackColor = Utility.GetColorToRoom(TypeOfPrenotation.SilverRoom);

            if (frmMultyAM is null || !frmMultyAM.frmOpened)
                btnEventMultyAM.BackColor = Utility.GetColorToRoom(TypeOfPrenotation.TwoRoom);
            if (frmMultyPM is null || !frmMultyPM.frmOpened)
                btnEventMultyAM.BackColor = Utility.GetColorToRoom(TypeOfPrenotation.TwoRoom);
        }

        /// <summary>
        /// Calcola il numero di bambini per il compleanno
        /// </summary>
        /// <param name="brd"></param>
        /// <param name="isAfterNoon"></param>
        /// <returns></returns>
        private int GetNumberOfCildren(List<Birthday> brd, bool isAfterNoon)
        {
            if (brd.Any())
            {
                foreach (var b in brd)
                {
                    if (isAfterNoon && b.HourToStart == TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo))
                        return b.NumOfChildren;
                    else
                        if (!isAfterNoon && b.HourToStart != TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo))
                        return b.NumOfChildren;
                }
            }
            return 0;
        }
        #endregion
    }
}
