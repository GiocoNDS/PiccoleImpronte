using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PiccoleImpronte.Classes
{
    public class Birthday : ClassBase
    {
        private string _dirBirthday, _fileBirthday;
        private bool _holidayDay;

        public string FirstName, LastName, PhoneNumber;
        public int NumOfChildren, NumMaxChildren;
        public bool CleaningRoom, IsPaid;
        public decimal ExtraTime, Deposit;
        public TypeOfPrenotation TypeOfPrenotation;
        public TimeSpan HourToStart;
        public DateTime Date;

        #region Load
        /// <summary>
        /// Creazione per il pagamento
        /// </summary>
        /// <param name="user"></param>
        /// <param name="tp"></param>
        public Birthday(string user, string tp = "") : base(user)
        {
            CreationFolders();
            _fileBirthday = Path.Combine(_dirBirthday, $"{_fileAccountingTitle}_birthday.txt");
            NumOfChildren = NumMaxChildren = 0;
            Deposit = 0;
            IsPaid = false;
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
            }
        }

        /// <summary>
        /// Creazione per la caparra
        /// </summary>
        /// <param name="holidayDay"></param>
        /// <param name="isMorning"></param>
        /// <param name="goldRoom"></param>
        /// <param name="silverRoom"></param>
        /// <param name="twoRooms"></param>
        /// <param name="exclusive"></param>
        public Birthday(bool holidayDay, bool isMorning, bool goldRoom, bool silverRoom, bool twoRooms, bool exclusive) : base()
        {
            CreationFolders();
            _fileBirthday = Path.Combine(_dirBirthday, $"{_fileAccountingTitle}_birthday.txt");
            _holidayDay = holidayDay;
            HourToStart = GetHourToStart(holidayDay, isMorning);
            TypeOfPrenotation = GetTypeOfPrenotation(goldRoom, silverRoom, twoRooms, exclusive);
            Deposit = 0;
            IsPaid = false;
        }

        private void CreationFolders()
        {
            _dirBirthday = Path.Combine(_appStartupPath, ".brd");
            if (!Directory.Exists(_dirBirthday))
                Directory.CreateDirectory(_dirBirthday);
            DirectoryInfo folder = new DirectoryInfo(_dirBirthday);
            folder.Attributes |= FileAttributes.Hidden;
        }

        private TimeSpan GetHourToStart(bool holidayDay, bool isMorning)
        {
            TimeSpan hourToStart;
            if (!holidayDay)
                hourToStart = TimeSpan.Parse(Properties.Settings.Default.Compleanno_OrarioPomeriggio_Settimanale);
            else
            {
                if (isMorning)
                    hourToStart = TimeSpan.Parse(Properties.Settings.Default.Compleanno_OarioMattina_Festivo);
                else
                    hourToStart = TimeSpan.Parse(Properties.Settings.Default.Compleanno_OrarioPomeriggio_Festivo);
            }
            return hourToStart;
        }
        private TypeOfPrenotation GetTypeOfPrenotation(bool goldRoom, bool silverRoom, bool twoRooms, bool exclusive)
        {
            if (goldRoom)
                return TypeOfPrenotation.GoldRoom;
            if (silverRoom)
                return TypeOfPrenotation.SilverRoom;
            if (twoRooms)
                return TypeOfPrenotation.TwoRoom;
            return TypeOfPrenotation.Exclusive;
        }
        #endregion

        /// <summary>
        /// Inserimento del nuova Caparra per il Compleanno
        /// </summary>
        /// <param name="amount"></param>
        public void SetNewLineForFile(decimal amount, bool deposit = true)
        {
            if (deposit)
                SetNewLineForFile($"{_roomStr} {Utility.Deposit}", _description, amount, false);
            else
                SetNewLineForFile($"{GetTextForTypeOfPrenotation(TypeOfPrenotation)} {Utility.Payment}", _description, amount, false);
        }

        /// <summary>
        /// Identificazione della Caparra idonea alla tipologia
        /// </summary>
        /// <returns></returns>
        public decimal GetCalculationDeposit()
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
                    }
                    break;
            }
            _roomStr = GetTextForTypeOfPrenotation(TypeOfPrenotation);

            if ((ExtraTime > (decimal)0.0) && CleaningRoom)
                _description = $"{Utility.ExtraTime} e {Utility.ExtraCleaning}";
            else
            {
                if (ExtraTime > (decimal)0.0)
                    _description = Utility.ExtraTime;
                if (CleaningRoom)
                    _description = Utility.ExtraCleaning;
            }
            return amount;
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
                        roomStr = Utility.RoomNameGold;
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
                        roomStr = Utility.RoomNameSilver;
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
                        roomStr = Utility.RoomNameTwoRoom;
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
                        roomStr = Utility.RoomNameExclusive;
                        if (_holidayDay)
                        {
                            amount = Properties.Settings.Default.Compleanno_Esclusiva;
                            if (ExtraTime > (decimal)0.0)
                                amount += ((Properties.Settings.Default.TempoExtra_Esclusiva / 2) * ExtraTime);
                        }
                    }
                    break;
            }
            SetNewLineForFile($"{roomStr} {Utility.Payment}", $"{FirstName} {LastName} {PhoneNumber}", amount, false);
            //newLineForFile = string.Format(Utility.CsvLayout, DateTime.Now.ToString(Utility.ddMMyyyy), $"{roomStr} {Utility.Payment}", $"{FirstName} {LastName} {PhoneNumber}", amount, _user);
            return amount;
        }

        /// <summary>
        /// Restituisce il testo da andare a mettere nei file
        /// </summary>
        /// <param name="typeOfPrenotation"></param>
        /// <returns></returns>
        private string GetTextForTypeOfPrenotation(TypeOfPrenotation typeOfPrenotation)
        {
            switch (typeOfPrenotation)
            {
                case TypeOfPrenotation.GoldRoom: return Utility.RoomNameGold;
                case TypeOfPrenotation.SilverRoom: return Utility.RoomNameSilver;
                case TypeOfPrenotation.TwoRoom: return Utility.RoomNameTwoRoom;
                case TypeOfPrenotation.Exclusive: return Utility.RoomNameExclusive;
            }
            return "";
        }

        /// <summary>
        /// Inserimento dei dati del nuovo Compleanno
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public bool SaveBirthday(decimal amount)
        {
            Utility.CreatedDirectory(_dirBirthday);
            try
            {
                var allFileLines = Utility.ReadFile(_fileBirthday);
                var lines = new List<string>();
                if (allFileLines.Count > 1)
                    lines.AddRange(allFileLines.Skip(1));
                lines.Add($"{Date:yyyy-MM-dd};{FirstName};{LastName};{PhoneNumber};{TypeOfPrenotation};{HourToStart};{ExtraTime};{CleaningRoom};{amount};0;false");
                var linesOrderByDate = lines
                    .OrderBy(line => DateTime.ParseExact(line.Split(';')[0], "yyyy-MM-dd", null))
                    .ToList();
                return WriteLinesInFile(_fileBirthday, lines);
            }
            catch
            {
                return false;
            }
        }

        #region Read Birday to Date
        /// <summary>
        /// Lettura della lista dei compleanni di una specifica data
        /// </summary>
        /// <param name="dateToSearch"></param>
        /// <param name="user"></param>
        public List<Birthday> ReadDataForDate(DateTime dateToSearch, string user)
        {
            var lines = Utility.ReadFile(_fileBirthday);
            var birthdays = new List<Birthday>();
            foreach (var line in lines)
            {
                var parts = line.Split(';');
                if (DateTime.TryParse(parts[0], out DateTime date) && date.Date == dateToSearch.Date)
                {
                    birthdays.Add(ConvertToBirday(line));
                }
            }
            return birthdays;
        }

        /// <summary>
        /// Conversione delle stringe lette dal file in Compleanni
        /// </summary>
        /// <param name="birthdaysStr"></param>
        /// <returns></returns>
        private Birthday ConvertToBirday(string birthdaysStr)
        {
            var aux = birthdaysStr.Split(';');
            return new Birthday(_user, aux[4])
            {
                Date = Convert.ToDateTime(aux[0]),
                FirstName = aux[1],
                LastName = aux[2],
                PhoneNumber = aux[3],
                HourToStart = TimeSpan.Parse(aux[5]),
                ExtraTime = Convert.ToInt32(aux[6]),
                CleaningRoom = Convert.ToBoolean(aux[7]),
                Deposit = Convert.ToDecimal(aux[8]),
                NumOfChildren = Convert.ToInt32(aux[9]),
                IsPaid = Convert.ToBoolean(aux[10]),
            };
        }
        #endregion

        /// <summary>
        /// Aggiornamento stato del compleanno
        /// </summary>
        /// <returns></returns>
        public bool RefreshPaymewnt(bool pay = true)
        {
            string tempPath = Path.Combine(_dirBirthday, "tmp");
            var findLine = $"{Date:yyyy-MM-dd};{FirstName};{LastName};{PhoneNumber};{TypeOfPrenotation};{HourToStart};{ExtraTime};{CleaningRoom};{Deposit};";

            _fileBirthday = Path.Combine(_dirBirthday, $"{_fileAccountingTitle}_birthday.txt");
            var lines = Utility.ReadFile(_fileBirthday);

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
                File.Delete(_fileBirthday);
                File.Move(tempPath, _fileBirthday);
                return true;
            }
            return false;
        }

        private bool WriteLinesInFile(string file, List<string> lines, bool useTitle = true)
        {
            var fileExists = File.Exists(file);

            using (StreamWriter sw = new StreamWriter(file, fileExists))
            {
                if (!fileExists && useTitle)
                    sw.WriteLine(Utility.TitleBirthday);
                foreach (var line in lines)
                {
                    sw.WriteLine(line);
                }
                sw.Close();
            }
            return true;
        }
    }
}