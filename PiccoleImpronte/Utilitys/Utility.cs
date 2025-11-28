using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PiccoleImpronte
{
    public class Utility
    {
        public string[] StaticUser = new string[] { "Silvia", "Steven" };

        public string fileAccountingYear { get; private set; }

        public string appStartupPath { get; set; }
        // Cartelle
        public string dirAccounting { get; set; }
        public string dirAccountingOld { get; set; }
        public string dirAccountingDark { get; set; }
        public string dirBirthday { get; set; }
        // Files
        public string fileAccountingTitle { get; set; }
        public string fileAccounting { get; set; }
        public string fileAccountingDark { get; set; }
        public string fileNotes { get; set; }

        public string user;

        #region Constructor
        public Utility()
        {
            appStartupPath = Application.StartupPath;
            fileAccountingTitle = DateTime.Now.ToString("yyyy-MM").Replace('-', '_');
            fileNotes = Path.Combine(appStartupPath, "Notes.txt");
            PresetAmmount();
            PresetBirthday();
        }
        #endregion

        #region Private
        // Creazione delle cartelle e dei file per la gestione della contabilità
        private void PresetAmmount()
        {
            dirAccounting = Path.Combine(appStartupPath, Translate.accounting);
            if (!Directory.Exists(dirAccounting))
                Directory.CreateDirectory(dirAccounting);
            fileAccountingYear = Path.Combine(dirAccounting, $"{DateTime.Now.ToString("yyyy")}_{Translate.accounting}{Translate.csv}");
            fileAccounting = Path.Combine(dirAccounting, $"{fileAccountingTitle}_{Translate.accounting}{Translate.csv}");

            dirAccountingDark = Path.Combine(appStartupPath, ".amd");
            if (!Directory.Exists(dirAccountingDark))
                Directory.CreateDirectory(dirAccountingDark);
            DirectoryInfo folderAccountingDark = new DirectoryInfo(dirAccountingDark);
            folderAccountingDark.Attributes |= FileAttributes.Hidden;
            fileAccountingDark = Path.Combine(dirAccountingDark, $"{fileAccountingTitle}_{Translate.accounting}{Translate.csv}");

            dirAccountingOld = Path.Combine(appStartupPath, Translate.accounting, ".old");
            if (!Directory.Exists(dirAccountingOld))
                Directory.CreateDirectory(dirAccountingOld);
            DirectoryInfo folderAccountingOld = new DirectoryInfo(dirAccountingOld);
            folderAccountingOld.Attributes |= FileAttributes.Hidden;
        }

        // Creazione delle cartelle e dei file per la gestione dei compleanni schedulati
        private void PresetBirthday()
        {
            dirBirthday = Path.Combine(appStartupPath, ".brd");
            if (!Directory.Exists(dirBirthday))
                Directory.CreateDirectory(dirBirthday);
            DirectoryInfo folder = new DirectoryInfo(dirBirthday);
            folder.Attributes |= FileAttributes.Hidden;
        }

        // Recupero del colore con codice esadecimale
        private Color ParseColorString(string hex)
        {
            int _a = Convert.ToInt32(hex.Substring(0, 2), 16);
            int _r = Convert.ToInt32(hex.Substring(2, 2), 16);
            int _g = Convert.ToInt32(hex.Substring(4, 2), 16);
            int _b = Convert.ToInt32(hex.Substring(6, 2), 16);

            return Color.FromArgb(_a, _r, _g, _b);
        }

        // Salva il colore per l'utente
        private void SaveUserColorToForms(Color newColor, string user)
        {
            var formBackColorUsers = Properties.Settings.Default.FormBackColorUser.Split(';');
            var newFormBackColorUsers = "";
            var userIsNew = true;
            foreach (var formBackColorUser in formBackColorUsers)
            {
                var items = formBackColorUser.Split('-');
                if (items.Length > 0)
                {
                    if (user == items[0])
                    {
                        newFormBackColorUsers += $"{user}-{newColor.Name};";
                        userIsNew = false;
                    }
                    else newFormBackColorUsers += $"{formBackColorUser};";
                }
            }
            if (userIsNew)
                newFormBackColorUsers += $"{user}-{newColor.Name};";
            newFormBackColorUsers = newFormBackColorUsers.Substring(0, newFormBackColorUsers.Length - 1);
            Properties.Settings.Default.FormBackColorUser = newFormBackColorUsers;
            Properties.Settings.Default.Save();
        }

        #region Day Manager
        // Ritorna se è un giorno Festivo
        private static bool GetIsHoliday(DateTime at)
        {
            bool isWeekend = at.DayOfWeek == DayOfWeek.Saturday || at.DayOfWeek == DayOfWeek.Sunday;
            bool italianHoliday = ItalianHoliday(at);
            return isWeekend || italianHoliday;
        }

        // Inserimento delle festività Italiane
        private static bool ItalianHoliday(DateTime today)
        {
            var festivita = new List<DateTime>
            {
                new DateTime(today.Year, 1, 1),   // Capodanno
                new DateTime(today.Year, 1, 6),   // Epifania
                new DateTime(today.Year, 4, 25),  // Liberazione
                new DateTime(today.Year, 5, 1),   // Lavoratori
                new DateTime(today.Year, 6, 2),   // Repubblica
                new DateTime(today.Year, 8, 15),  // Ferragosto
                new DateTime(today.Year, 11, 1),  // Ognissanti
                new DateTime(today.Year, 12, 8),  // Immacolata
                new DateTime(today.Year, 12, 25), // Natale
                new DateTime(today.Year, 12, 26)  // Santo Stefano
            };

            DateTime pasqua = CalcolaPasqua(today.Year);
            festivita.Add(pasqua);
            festivita.Add(pasqua.AddDays(1));

            return festivita.Exists(f => f.Date == today.Date);
        }

        // Calcolo della Pascqua
        private static DateTime CalcolaPasqua(int anno)
        {
            int a = anno % 19;
            int b = anno / 100;
            int c = anno % 100;
            int d = b / 4;
            int e = b % 4;
            int f = (b + 8) / 25;
            int g = (b - f + 1) / 3;
            int h = (19 * a + b - d - g + 15) % 30;
            int i = c / 4;
            int k = c % 4;
            int l = (32 + 2 * e + 2 * i - h - k) % 7;
            int m = (a + 11 * h + 22 * l) / 451;
            int mese = (h + l - 7 * m + 114) / 31;
            int giorno = ((h + l - 7 * m + 114) % 31) + 1;

            return new DateTime(anno, mese, giorno);
        }
        #endregion
        #endregion

        #region Public
        #region Colors Manager
        /// <summary>
        /// Ritorna il colore di default
        /// </summary>
        /// <returns>Properties.Settings.Default.FormBackColorDefault</returns>
        public Color GetColorToDefault() { return Color.FromName(Properties.Settings.Default.FormBackColorDefault); }

        /// <summary>
        /// Ritorna il colore scelto dal l'utente in uso
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public Color GetColorToForms(string user)
        {
            var formBackColorUsers = Properties.Settings.Default.FormBackColorUser.Split(';');
            foreach (var formBackColorUser in formBackColorUsers)
            {
                var items = formBackColorUser.Split('-');
                if (items.Length > 0)
                {
                    if (user == items[0])
                    {
                        var c = Color.FromName(items[1]);
                        if (c.A == 0 && c.R == 0 && c.G == 0 && c.B == 0)
                        {
                            return ParseColorString(items[1]);
                        }
                        return Color.FromName(items[1]);
                    }
                }
            }
            return GetColorToDefault();
        }

        /// <summary>
        /// Ritorna il colore del compleanno selezionato
        /// </summary>
        /// <param name="typeOfPrenotation"></param>
        /// <returns></returns>
        public Color GetColorToRoom(TypeOfPrenotation typeOfPrenotation)
        {
            switch (typeOfPrenotation)
            {
                case TypeOfPrenotation.GoldRoom: return Color.Gold;
                case TypeOfPrenotation.SilverRoom: return Color.Silver;
                case TypeOfPrenotation.TwoRoom: return Color.DodgerBlue;
                case TypeOfPrenotation.Exclusive: return Color.Red;
            }
            return GetColorToDefault();
        }

        /// <summary>
        /// Imposta il colore scelto dall'utente in uso
        /// </summary>
        /// <returns></returns>
        public Color ChangeColorForUser()
        {
            var colDiaChengeBackColor = new ColorDialog();
            colDiaChengeBackColor.ShowDialog();
            var newColor = colDiaChengeBackColor.Color;
            SaveUserColorToForms(newColor, user);
            return newColor;
        }
        #endregion

        #region File Manager
        /// <summary>
        /// Scrittura di una liena nel file
        /// </summary>
        /// <param name="file"></param>
        /// <param name="line"></param>
        /// <returns></returns>
        public bool WriteOneLineInFile(string file, string line) { return WriteMoreLinesInFile(file, new List<string> { line }); }

        /// <summary>
        /// Lettura intera del file di testo
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public List<string> ReadFile(string file)
        {
            var lines = new List<string>();
            if (File.Exists(file))
            {
                StreamReader sr = new StreamReader(file);
                while (!sr.EndOfStream)
                {
                    lines.Add(sr.ReadLine());
                }
                sr.Close();
            }
            return lines;
        }

        /// <summary>
        /// Scrittura di più liene nel file
        /// </summary>
        /// <param name="file"></param>
        /// <param name="lines"></param>
        /// <param name="useTitle"></param>
        /// <returns></returns>
        public bool WriteMoreLinesInFile(string file, List<string> lines, bool useTitle = true)
        {
            var fileExists = File.Exists(file);
            try
            {
                using (StreamWriter sw = new StreamWriter(file, fileExists))
                {
                    if (!fileExists && useTitle)
                        sw.WriteLine(Translate.CsvTitle);
                    foreach (var line in lines)
                    {
                        sw.WriteLine(line);
                    }
                    sw.Close();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region Day Manager
        /// <summary>
        /// Ritorna se il giorno è festivo, e nel caso lo fosse imposta se il compleanno è di mattina o pomeriggio
        /// </summary>
        /// <param name="chkHoliday"></param>
        /// <param name="chkWeekly"></param>
        /// <param name="chkMorning"></param>
        /// <param name="holidayDay"></param>
        /// <param name="isMorning"></param>
        public void GetHolidayDayAndIsMorning(DateTime at, bool chkHoliday, bool chkWeekly, bool chkMorning, out bool holidayDay, out bool isMorning)
        {
            isMorning = false;
            holidayDay = GetIsHoliday(at);

            if (chkHoliday)
                holidayDay = true;
            if (chkWeekly)
                holidayDay = false;
            if (chkMorning)
                isMorning = true;

            if (holidayDay)
                isMorning = GetMessage(Translate.msgIsMorning, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>
        /// Ritorna se attualmente siamo nel pomeriggio
        /// </summary>
        /// <returns></returns>
        public bool GetIsAfterNoon()
        {
            var noon = new TimeSpan(12, 0, 0);
            var dt = DateTime.Now;
            return (dt.TimeOfDay < noon);
        }
        #endregion

        /// <summary>
        /// Blocco per gli utenti Admin
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public bool GetIsStaticUser(string user)
        {
            return StaticUser[0] == user || StaticUser[1] == user;
        }

        /// <summary>
        /// Slitta gli elementi in e li ordina per alfebeto
        /// </summary>
        /// <param name="text"></param>
        /// <param name="split">Di default ;</param>
        /// <returns></returns>
        public IOrderedEnumerable<string> SplitAndOrdeBy(string text, char split = ';')
        {
            return text.Split(split).OrderBy(u => u, StringComparer.CurrentCultureIgnoreCase);
        }

        /// <summary>
        /// Creazione dei messaggi
        /// </summary>
        /// <param name="msg">messaggio</param>
        /// <param name="msbB">è un errore?</param>
        /// <param name="msbI">è un errore?</param>
        /// <returns></returns>
        public DialogResult GetMessage(string msg, MessageBoxButtons msbB, MessageBoxIcon msbI)
        {
            var str = msg;
            var title = "";
            switch (msbI)
            {
                case MessageBoxIcon.Error: { str = string.Format(Translate.msg_ErrorText, msg); title = "Error"; } break;
                case MessageBoxIcon.Question: { title = "Question"; } break;
                case MessageBoxIcon.Information: { title = "Information"; } break;
                case MessageBoxIcon.Exclamation: { title = "Exclamation"; } break;
                default: title = ""; break;
            }
            return MessageBox.Show(str, title, msbB, msbI);
        }

        /// <summary>
        /// Pulizia ed inserimento degli elementi nella ComboBox
        /// </summary>
        /// <param name="cmb"></param>
        /// <param name="items"></param>
        public void ComboBoxItemsAdd(ComboBox cmb, IOrderedEnumerable<string> items)
        {
            cmb.Items.Clear();
            foreach (var item in items)
            {
                cmb.Items.Add(item);
            }
        }

        /// <summary>
        /// Avvia nuovo processo
        /// </summary>
        /// <param name="programName">Nome del programma da usare</param>
        /// <param name="argument">nome del file da aprire</param>
        public void ProcessStart(string programName, string argument)
        {
            if (!string.IsNullOrEmpty(argument))
                Process.Start(programName, argument);
        }
        #endregion
    }
}