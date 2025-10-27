using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PiccoleImpronte.Events.Birthday
{
    public partial class ucBirthdayCalendar : UserControl
    {
        private Utility _ut;
        private List<BirthdayManager> _golds;
        private List<BirthdayManager> _silvers;
        private List<BirthdayManager> _multys;
        private FrmBirthday frmGoldAM, frmSilverAM, frmMultyAM, frmGoldPM, frmSilverPM, frmMultyPM;
        private Color _selecetedEvent;

        #region Constructor
        public ucBirthdayCalendar(Utility ut)
        {
            InitializeComponent();
            _ut = ut;
            _selecetedEvent = _ut.GetColorToDefault();
            tmrRefresh.Start();
        }
        #endregion

        #region Private
        #region Slection Date and show the Birthday
        private void ucEvent_Load(object sender, EventArgs e) { LoadEventData(); }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { LoadEventData(); }

        private void LoadEventData()
        {
            var auxBirthday = new BirthdayManager(_ut);
            var birthdays = auxBirthday.ReadDataForDate(detBirthday.Value, _ut.user);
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
                                    ChangeDataButtonText(btnEventGoldAM, birthday, _ut.GetColorToRoom(birthday.TypeOfPrenotation));
                                else
                                    ChangeDataButtonText(btnEventGoldPM, birthday, _ut.GetColorToRoom(birthday.TypeOfPrenotation));
                            }
                            break;

                        case TypeOfPrenotation.SilverRoom:
                            {
                                _silvers.Add(birthday);
                                if (birthday.HourToStart == TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo))
                                    ChangeDataButtonText(btnEventSilverAM, birthday, _ut.GetColorToRoom(birthday.TypeOfPrenotation));
                                else
                                    ChangeDataButtonText(btnEventSilverPM, birthday, _ut.GetColorToRoom(birthday.TypeOfPrenotation));
                            }
                            break;

                        case TypeOfPrenotation.TwoRoom:
                        case TypeOfPrenotation.Exclusive:
                            {
                                _multys.Add(birthday);
                                if (birthday.HourToStart == TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo))
                                    ChangeDataButtonText(btnEventMultyAM, birthday, _ut.GetColorToRoom(birthday.TypeOfPrenotation));
                                else
                                    ChangeDataButtonText(btnEventMultyPM, birthday, _ut.GetColorToRoom(birthday.TypeOfPrenotation));
                            }
                            break;
                    }
                }
            }
        }
        private void ChangeDataButtonText(Button btn, BirthdayManager brt, Color c)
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

            _golds = new List<BirthdayManager>();
            _silvers = new List<BirthdayManager>();
            _multys = new List<BirthdayManager>();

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
                var gold = _golds.Where(x => x.HourToStart == TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo)).ToList();
                if (gold != null && (frmGoldAM is null || !frmGoldAM.frmOpened))
                {
                    frmGoldAM = new FrmBirthday(_ut, gold);
                    frmGoldAM.Show();
                    btnEventGoldAM.BackColor = _selecetedEvent;
                }
            }
        }
        private void btnEventGoldPM_Click(object sender, EventArgs e)
        {
            if (_golds.Any())
            {
                var gold = _golds.Where(x => x.HourToStart != TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo)).ToList();
                if (gold != null && (frmGoldPM is null || !frmGoldPM.frmOpened))
                {
                    frmGoldPM = new FrmBirthday(_ut, gold);
                    frmGoldPM.Show();
                    btnEventGoldPM.BackColor = _selecetedEvent;
                }
            }
        }

        private void btnEventSilverAM_Click(object sender, EventArgs e)
        {
            if (_silvers.Any())
            {
                var silver = _silvers.Where(x => x.HourToStart == TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo)).ToList();
                if (silver != null && (frmSilverAM is null && !frmSilverAM.frmOpened))
                {
                    frmSilverAM = new FrmBirthday(_ut, silver);
                    frmSilverAM.Show();
                    btnEventSilverAM.BackColor = _selecetedEvent;
                }
            }
        }
        private void btnEventSilverPM_Click(object sender, EventArgs e)
        {
            if (_silvers.Any())
            {
                var silver = _silvers.Where(x => x.HourToStart != TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo)).ToList();
                if (silver != null && (frmSilverPM is null || !frmSilverPM.frmOpened))
                {
                    frmSilverPM = new FrmBirthday(_ut, silver);
                    frmSilverPM.Show();
                    btnEventSilverPM.BackColor = _selecetedEvent;
                }
            }
        }

        private void btnEventMultyAM_Click(object sender, EventArgs e)
        {
            if (_multys.Any())
            {
                var _multy = _multys.Where(x => x.HourToStart == TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo)).ToList();
                if (_multy != null && (frmMultyAM is null || !frmMultyAM.frmOpened))
                {
                    frmMultyAM = new FrmBirthday(_ut, _multy);
                    frmMultyAM.Show();
                    btnEventMultyAM.BackColor = _selecetedEvent;
                }
            }
        }
        private void btnEventMultyPM_Click(object sender, EventArgs e)
        {
            if (_multys.Any())
            {
                var _multy = _multys.Where(x => x.HourToStart != TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo)).ToList();
                if (_multy != null && (frmMultyPM is null || !frmMultyPM.frmOpened))
                {
                    frmMultyPM = new FrmBirthday(_ut, _multy);
                    frmMultyPM.Show();
                    btnEventMultyPM.BackColor = _selecetedEvent;
                }
            }
        }
        #endregion

        #region Number of Children
        private void tmrRefresh_Tick(object sender, EventArgs e)
        {
            var isAfterNoon = _ut.GetIsAfterNoon();
            var num = GetNumberOfCildren(_golds, isAfterNoon);
            num += GetNumberOfCildren(_silvers, isAfterNoon);
            num += GetNumberOfCildren(_multys, isAfterNoon);
            lblAssignedEntrances.Text = string.Format(Translate.ucEventNumOfChildren, (Properties.Settings.Default.Compleanno_Bambini - num));

            if (frmGoldAM is null || !frmGoldAM.frmOpened)
                btnEventGoldAM.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.GoldRoom);
            if (frmGoldPM is null || !frmGoldPM.frmOpened)
                btnEventGoldPM.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.GoldRoom);

            if (frmSilverAM is null || !frmSilverAM.frmOpened)
                btnEventSilverAM.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.SilverRoom);
            if (frmSilverPM is null || !frmSilverPM.frmOpened)
                btnEventSilverPM.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.SilverRoom);

            if (frmMultyAM is null || !frmMultyAM.frmOpened)
                btnEventMultyAM.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.TwoRoom);
            if (frmMultyPM is null || !frmMultyPM.frmOpened)
                btnEventMultyPM.BackColor = _ut.GetColorToRoom(TypeOfPrenotation.TwoRoom);
        }

        // Calcola il numero di bambini per il compleanno
        private int GetNumberOfCildren(List<BirthdayManager> brd, bool isAfterNoon)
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
        #endregion

        #region Public
        #endregion
    }
}
