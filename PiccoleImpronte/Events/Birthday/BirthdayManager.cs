using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PiccoleImpronte.Events.Birthday
{
    public class BirthdayManager : EventEntryBase
    {
        private bool _holidayDay;
        private string fileBirthday;

        // Proprietà
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public int NumOfChildren { get; set; }
        public int NumMaxChildren { get; set; }
        public bool CleaningRoom { get; set; }
        public bool IsPaid { get; set; }
        public decimal ExtraTime { get; set; }
        public decimal Deposit { get; set; }
        public TypeOfPrenotation TypeOfPrenotation { get; set; }
        public TimeSpan HourToStart { get; set; }
        public DateTime Date { get; set; }
        public Color Color { get; set; }

        #region Constructor
        /// <summary>
        /// Creazione per il pagamento
        /// </summary>
        /// <param name="ut"></param>
        public BirthdayManager(Utility ut) : base(ut)
        {
            NumOfChildren = NumMaxChildren = 0;
            Deposit = 0;
            IsPaid = false;
        }
        #endregion

        #region Private 
        // Ritorna il testo da andare a mettere nei file
        private string GetTextForTypeOfPrenotation(TypeOfPrenotation typeOfPrenotation)
        {
            switch (typeOfPrenotation)
            {
                case TypeOfPrenotation.GoldRoom: return Translate.RoomNameGold;
                case TypeOfPrenotation.SilverRoom: return Translate.RoomNameSilver;
                case TypeOfPrenotation.TwoRoom: return Translate.RoomNameTwoRoom;
                case TypeOfPrenotation.Exclusive: return Translate.RoomNameExclusive;
            }
            return "";
        }

        // Scrive nel file dei compleanni
        private bool WriteLinesInFile(string file, List<string> lines, bool useTitle = true)
        {
            var fileExists = File.Exists(file);

            using (StreamWriter sw = new StreamWriter(file, fileExists))
            {
                if (!fileExists && useTitle)
                    sw.WriteLine(Translate.TitleBirthday);
                foreach (var line in lines)
                {
                    sw.WriteLine(line);
                }
                sw.Close();
            }
            return true;
        }

        // Converte una stringa in TypeOfPrenotation e setta la capienza massima
        private TypeOfPrenotation ConvertTypeOfPrenotation(string tp)
        {
            if (tp != "")
            {
                Enum.TryParse(tp, out TypeOfPrenotation typeOfPrenotation);
                TypeOfPrenotation = typeOfPrenotation;
                switch (typeOfPrenotation)
                {
                    case TypeOfPrenotation.GoldRoom: NumMaxChildren = 25; break;
                    case TypeOfPrenotation.SilverRoom: NumMaxChildren = 20; break;
                    default: NumMaxChildren = 45; break;
                }
                return TypeOfPrenotation;
            }
            return TypeOfPrenotation.None;
        }

        // Identificazione della Caparra idonea alla tipologia
        private decimal GetDepositToBirthday()
        {
            decimal amount = 0;
            switch (TypeOfPrenotation)
            {
                case TypeOfPrenotation.GoldRoom:
                    {
                        if (_holidayDay)
                            amount = Properties.Settings.Default.Caparra_SalaOro_Festivo;
                        else
                            amount = Properties.Settings.Default.Caparra_SalaOro_Settimanale;
                    }
                    break;

                case TypeOfPrenotation.SilverRoom:
                    {
                        if (_holidayDay)
                            amount = Properties.Settings.Default.Caparra_SalaArgento_Festivo;
                        else
                            amount = Properties.Settings.Default.Caparra_SalaArgento_Settimanale;
                    }
                    break;

                case TypeOfPrenotation.TwoRoom:
                    {
                        if (_holidayDay)
                            amount = Properties.Settings.Default.Caparra_DueSale_Festivo;
                        else
                            amount = Properties.Settings.Default.Caparra_DueSale_Settimanale;
                    }
                    break;

                case TypeOfPrenotation.Exclusive:
                    {
                        if (_holidayDay)
                            amount = Properties.Settings.Default.Caparra_Esclusiva;
                        else _ut.GetMessage(Translate.msgNotHolidayDayToExclusive, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;
            }
            _roomStr = GetTextForTypeOfPrenotation(TypeOfPrenotation);

            if ((ExtraTime > (decimal)0.0) && CleaningRoom)
                _description = $"{Translate.ExtraTime} e {Translate.ExtraCleaning}";
            else
            {
                if (ExtraTime > (decimal)0.0)
                    _description = Translate.ExtraTime;
                if (CleaningRoom)
                    _description = Translate.ExtraCleaning;
            }
            return amount;
        }
        #endregion

        #region Public
        /// <summary>
        /// Verifica la validità dei dati
        /// </summary>
        /// <param name="goldRoom"></param>
        /// <param name="silverRoom"></param>
        /// <param name="twoRooms"></param>
        /// <param name="exclusive"></param>
        /// <param name="txtFirstName"></param>
        /// <param name="txtLastName"></param>
        /// <param name="txtPhoneNumber"></param>
        /// <returns></returns>
        public bool ValidateAndSave(bool goldRoom, bool silverRoom, bool twoRooms, bool exclusive,
                                    string txtFirstName, string txtLastName, string txtPhoneNumber)
        {
            if (goldRoom || silverRoom || twoRooms || exclusive)
            {
                if (!string.IsNullOrEmpty(txtFirstName) && !string.IsNullOrEmpty(txtLastName) && !string.IsNullOrEmpty(txtPhoneNumber))
                {
                    return true;
                }
                else _ut.GetMessage(Translate.msgEmptyUserData, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else _ut.GetMessage(Translate.msgCategoryNotSelected, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        /// <summary>
        /// Calcola la caparra in base al compleanno
        /// </summary>
        /// <param name="date"></param>
        /// <param name="txtFirstName"></param>
        /// <param name="txtLastName"></param>
        /// <param name="txtPhoneNumber"></param>
        /// <param name="numExtraTime"></param>
        /// <param name="chkRoomCleaning"></param>
        /// <param name="chkHoliday"></param>
        /// <param name="chkWeekly"></param>
        /// <param name="chkMorning"></param>
        /// <param name="goldRoom"></param>
        /// <param name="silverRoom"></param>
        /// <param name="twoRooms"></param>
        /// <param name="exclusive"></param>
        /// <returns></returns>
        public decimal NewBirthday(DateTime date, string txtFirstName, string txtLastName, string txtPhoneNumber, decimal numExtraTime, bool chkRoomCleaning,
                                bool chkHoliday, bool chkWeekly, bool chkMorning,
                                bool goldRoom, bool silverRoom, bool twoRooms, bool exclusive)
        {
            _ut.GetHolidayDayAndIsMorning(date, chkHoliday, chkWeekly, chkMorning, out bool holidayDay, out bool isMorning);
            Date = date;
            FirstName = txtFirstName;
            LastName = txtLastName;
            PhoneNumber = txtPhoneNumber;
            ExtraTime = numExtraTime;
            CleaningRoom = chkRoomCleaning;
            _holidayDay = holidayDay;
            #region Orario del compleanno
            if (!holidayDay)
                HourToStart = TimeSpan.Parse(Properties.Settings.Default.Compleanno_OrarioPomeriggio_Settimanale);
            else
            {
                if (isMorning)
                    HourToStart = TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo);
                else
                    HourToStart = TimeSpan.Parse(Properties.Settings.Default.Compleanno_OrarioPomeriggio_Festivo);
            }
            #endregion
            #region Tipologia di compleanno
            TypeOfPrenotation = TypeOfPrenotation.None;
            if (goldRoom && !silverRoom && !twoRooms && !exclusive)
                TypeOfPrenotation = TypeOfPrenotation.GoldRoom;
            if (!goldRoom && silverRoom && !twoRooms && !exclusive)
                TypeOfPrenotation = TypeOfPrenotation.SilverRoom;
            if (!goldRoom && !silverRoom && twoRooms && !exclusive)
                TypeOfPrenotation = TypeOfPrenotation.TwoRoom;
            if (!goldRoom && !silverRoom && !twoRooms && exclusive)
                TypeOfPrenotation = TypeOfPrenotation.Exclusive;
            #endregion
            return GetDepositToBirthday();
        }

        /// <summary>
        /// Inserimento del nuova Caparra per il Compleanno
        /// </summary>
        /// <param name="amount"></param>
        public void SetNewLineForFile(decimal amount, bool deposit = true)
        {
            if (deposit)
                SetNewLineForFile($"{_roomStr} {Translate.Deposit}", _description, amount, false);
            else
                SetNewLineForFile($"{GetTextForTypeOfPrenotation(TypeOfPrenotation)} {Translate.Payment}", _description, amount, false);
        }

        /// <summary>
        /// Identificazione della Spesa idonea alla tipologia + eventuali extra
        /// </summary>
        /// <returns></returns>
        public decimal GetCalculationPayment()
        {
            decimal amount = 0;
            string roomStr = "";
            switch (TypeOfPrenotation)
            {
                case TypeOfPrenotation.GoldRoom:
                    {
                        roomStr = Translate.RoomNameGold;
                        if (_holidayDay)
                        {
                            amount = Properties.Settings.Default.Compleanno_SalaOro_Festivo;
                            if (ExtraTime > (decimal)0.0)
                                amount += ((Properties.Settings.Default.TempoExtra_SalaArgento_Festivo / 2) * ExtraTime);
                        }
                        else
                        {
                            amount = Properties.Settings.Default.Compleanno_SalaOro_Settimanale;
                            if (ExtraTime > (decimal)0.0)
                                amount += ((Properties.Settings.Default.TempoExtra_SalaArgento_Settimanale / 2) * ExtraTime);
                        }
                    }
                    break;

                case TypeOfPrenotation.SilverRoom:
                    {
                        roomStr = Translate.RoomNameSilver;
                        if (_holidayDay)
                        {
                            amount = Properties.Settings.Default.Compleanno_SalaArgento_Festivo;
                            if (ExtraTime > (decimal)0.0)
                                amount += ((Properties.Settings.Default.TempoExtra_SalaOro_Festivo / 2) * ExtraTime);
                        }
                        else
                        {
                            amount = Properties.Settings.Default.Compleanno_SalaArgento_Settimanale;
                            if (ExtraTime > (decimal)0.0)
                                amount += ((Properties.Settings.Default.TempoExtra_SalaOro_Settimanele / 2) * ExtraTime);
                        }
                    }
                    break;

                case TypeOfPrenotation.TwoRoom:
                    {
                        roomStr = Translate.RoomNameTwoRoom;
                        if (_holidayDay)
                        {
                            amount = Properties.Settings.Default.Compleanno_DueSale_Festivo;
                            if (ExtraTime > (decimal)0.0)
                                amount += ((Properties.Settings.Default.TempoExtra_SalaOro_Festivo / 2) * ExtraTime);
                        }
                        else
                        {
                            amount = Properties.Settings.Default.Compleanno_DueSale_Settimanale;
                            if (ExtraTime > (decimal)0.0)
                                amount += ((Properties.Settings.Default.TempoExtra_DueSale_Settimanele / 2) * ExtraTime);
                        }
                    }
                    break;

                case TypeOfPrenotation.Exclusive:
                    {
                        roomStr = Translate.RoomNameExclusive;
                        if (_holidayDay)
                        {
                            amount = Properties.Settings.Default.Compleanno_Esclusiva;
                            if (ExtraTime > (decimal)0.0)
                                amount += ((Properties.Settings.Default.TempoExtra_Esclusiva / 2) * ExtraTime);
                        }
                    }
                    break;
            }
            SetNewLineForFile($"{roomStr} {Translate.Payment}", $"{FirstName} {LastName} {PhoneNumber}", amount, false);
            //newLineForFile = string.Format(Utility.CsvLayout, DateTime.Now.ToString(Utility.ddMMyyyy), $"{roomStr} {Utility.Payment}", $"{FirstName} {LastName} {PhoneNumber}", amount, _user);
            return amount;
        }

        /// <summary>
        /// Inserimento dei dati del nuovo Compleanno
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public bool SaveBirthday(decimal amount)
        {
            try
            {
                fileBirthday = Path.Combine(_ut.dirBirthday, $"{Date.ToString("yyyy-MM").Replace('-','_')}_birthday.txt");
                var allFileLines = _ut.ReadFile(fileBirthday);
                File.Delete(fileBirthday);
                var lines = new List<string>();
                if (allFileLines.Count > 1)
                    lines.AddRange(allFileLines.Skip(1));
                lines.Add($"{Date:yyyy-MM-dd};{FirstName};{LastName};{PhoneNumber};{TypeOfPrenotation};{HourToStart};{ExtraTime};{CleaningRoom};{amount};0;false");
                var linesOrderByDate = lines
                    .OrderBy(line => DateTime.ParseExact(line.Split(';')[0], "yyyy-MM-dd", null))
                    .ToList();
                return WriteLinesInFile(fileBirthday, linesOrderByDate);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Lettura della lista dei compleanni di una specifica data
        /// </summary>
        /// <param name="dateToSearch"></param>
        /// <param name="user"></param>
        public List<BirthdayManager> ReadDataForDate(DateTime dateToSearch, string user)
        {
            var birthdays = new List<BirthdayManager>();
            fileBirthday = Path.Combine(_ut.dirBirthday, $"{dateToSearch.ToString("yyyy-MM").Replace('-', '_')}_birthday.txt");
            var lines = _ut.ReadFile(fileBirthday);
            foreach (var line in lines)
            {
                var parts = line.Split(';');
                if (DateTime.TryParse(parts[0], out DateTime date) && date.Date == dateToSearch.Date)
                {
                    var aux = line.Split(';');
                    birthdays.Add(new BirthdayManager(_ut)
                    {
                        Date = Convert.ToDateTime(aux[0]),
                        FirstName = aux[1],
                        LastName = aux[2],
                        PhoneNumber = aux[3],
                        TypeOfPrenotation = ConvertTypeOfPrenotation(aux[4]),
                        HourToStart = TimeSpan.Parse(aux[5]),
                        ExtraTime = Convert.ToInt32(aux[6]),
                        CleaningRoom = Convert.ToBoolean(aux[7]),
                        Deposit = Convert.ToDecimal(aux[8]),
                        NumOfChildren = Convert.ToInt32(aux[9]),
                        IsPaid = Convert.ToBoolean(aux[10]),
                    });
                }
            }
            return birthdays;
        }

        /// <summary>
        /// Aggiornamento stato del compleanno
        /// </summary>
        /// <returns></returns>
        public bool RefreshPaymewnt(bool pay = true)
        {
            string tempPath = Path.Combine(_ut.dirBirthday, "tmp");
            var findLine = $"{Date:yyyy-MM-dd};{FirstName};{LastName};{PhoneNumber};{TypeOfPrenotation};{HourToStart};{ExtraTime};{CleaningRoom};{Deposit};";

            fileBirthday = Path.Combine(_ut.dirBirthday, $"{_ut.fileAccountingTitle}_birthday.txt");
            var lines = _ut.ReadFile(fileBirthday);

            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Contains(findLine))
                {
                    var parts = lines[i].Split(';');
                    if (!pay)
                        lines[i] = $"{findLine}{NumOfChildren};{parts[parts.Length - 1]}";
                    else
                        lines[i] = $"{findLine}{NumOfChildren};true";
                }
            }

            File.Delete(tempPath);
            if (WriteLinesInFile(tempPath, lines, false))
            {
                File.Delete(fileBirthday);
                File.Move(tempPath, fileBirthday);
                return true;
            }
            return false;
        }
        #endregion
    }
}