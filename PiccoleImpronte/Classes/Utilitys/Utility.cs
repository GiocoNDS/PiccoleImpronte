using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PiccoleImpronte.Classes
{
    public class Utility
    {
        #region Static String
        private string _notes;
        public static string[] StaticUser = new string[] { "Silvia", "Steven" };

        #region Generic
        public static string ProgramName = "excel.exe", FolderName = "explorer.exe",
                             ddMMyyyy = "dd/MM/yyyy", Deposit = "Caparra", Payment = "Saldo",
                             frmLayout = "Compleanno {0} {1}\nTelefono: {2}\n\nExtra: {3}-{4}", lblText_lblUser = "Ciao {0}!",
                             CsvTitle = "Giorno;Tipologia;Descrizione;Importo;Registrato da",
                             CsvEnd = "------;---------;----------;-------;--------------", CsvLayout = "{0};{1};{2};{3};{4}",
                             FileIsOpened = "Verifica che il file della contabilità non si a aperto.\nNel caso chiudilo e salva nuovamente.",
                             YearAccounting = "{0};;Saldo fine mese{1};{2};";
        #endregion

        #region Birthday
        public static string Birthday = "Compleanno", ExtraTime = "Tempo extra", ExtraCleaning = "Pulizia della sala",
                             RoomNameGold = "Sala Oro", RoomNameSilver = "Sala Argento", RoomNameTwoRoom = "2 Sale", RoomNameExclusive = "Esclusiva",
                             TitleBirthday = "Giorno del compleanno;Nome;Cognome;Telefono;Prenotazione;Orario;Tempo Extra;Pulizia;Saldo;Numero Bimbi;Contabilizato";

        public static string ucEventNumOfChildren = "Ingressi liberi {0}";
        #endregion

        #region PlayGround
        public static string PlayGround = "Parco giochi", Packet = "Pacchetto";
        #endregion

        #region Extra Input or Output [Outflows - Revenue]
        public static string Outflows = "Uscita", Revenue = "Entrata";
        #endregion

        #region MessageBox
        public static string msgTitle_Error = "Error", msg_ErrorText = "Errore: {0}",
                             msgCategoryNotSelected = "Nessuna categoria selezionata",
                             msgEmptyUserData = "Dati anagrafici mancanti",
                             msgAmountIs0 = "Importo è 0€",
                             msgStaticUser = "Questo utente {0} non può essere rimosso essendo la proprietaria",
                             msgUserWrong = "L'utente scelto non è valido. {0} non è presente.",
                             msgHaventCalculatedAmount = "Non è stata calcolata nessuna caparra per il compleanno",
                             msgInsertNotOk = "Salvataggio non eseguito";

        public static string msgTitle_Information = "Information",
                             msgInsertOk = "{0} inserito",
                             msgIsMorning = "Il compleanno è per un giorno festivo del mattino?",
                             msgWhereAreSure = "Sei certa-o di voler procedere con l'inserimento di questo pagamento?\nImporto di {0}€";
        #endregion
        #endregion

        public Utility()
        {
        }

        /// <summary>
        /// Creazione dei messaggi
        /// </summary>
        /// <param name="msg">messaggio</param>
        /// <param name="msbB">è un errore?</param>
        /// <param name="msbI">è un errore?</param>
        /// <returns></returns>
        public static DialogResult GetMessage(string msg, MessageBoxButtons msbB, MessageBoxIcon msbI)
        {
            var str = msg;
            if (msbI == MessageBoxIcon.Error)
            {
                str = string.Format(msg_ErrorText, msg);
            }
            return MessageBox.Show(str, msgTitle_Information, msbB, msbI);
        }

        #region Get Colors
        /// <summary>
        /// Ritorna il colore di default
        /// </summary>
        /// <returns>Properties.Settings.Default.FormBackColorDefault</returns>
        public static Color GetColorToDefault() { return Color.FromName(Properties.Settings.Default.FormBackColorDefault); }
        /// <summary>
        /// Ritorna il colore scelto dal l'utente in uso
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public static Color GetColorToForms(string user)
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
        /// Recupero del colore con codice esadecimale
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private static Color ParseColorString(string input)
        {
            string hex = "ff80ffff";
            int _a = Convert.ToInt32(hex.Substring(0, 2), 16);
            int _r = Convert.ToInt32(hex.Substring(2, 2), 16);
            int _g = Convert.ToInt32(hex.Substring(4, 2), 16);
            int _b = Convert.ToInt32(hex.Substring(6, 2), 16);

            return Color.FromArgb(_a, _r, _g, _b);
        }

        /// <summary>
        /// Ritorna il colore del compleanno selezionato
        /// </summary>
        /// <param name="typeOfPrenotation"></param>
        /// <returns></returns>
        public static Color GetColorToRoom(TypeOfPrenotation typeOfPrenotation)
        {
            switch (typeOfPrenotation)
            {
                case TypeOfPrenotation.GoldRoom: return Color.Gold;
                case TypeOfPrenotation.SilverRoom: return Color.Silver;
                case TypeOfPrenotation.TwoRoom: return Color.DodgerBlue;
                case TypeOfPrenotation.Exclusive: return Color.Red;
            }
            return Utility.GetColorToDefault();
        }

        /// <summary>
        /// Imposta il colore scelto dall'utente in uso
        /// </summary>
        /// <param name="newColor"></param>
        /// <param name="user"></param>
        public static void SaveUserColorToForms(Color newColor, string user)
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
            if(userIsNew)
                newFormBackColorUsers += $"{user}-{newColor.Name};";
            newFormBackColorUsers = newFormBackColorUsers.Substring(0, newFormBackColorUsers.Length - 1);
            Properties.Settings.Default.FormBackColorUser = newFormBackColorUsers;
            Properties.Settings.Default.Save();
        }
        #endregion

        /// <summary>
        /// Blocco per gli utenti Admin
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public static bool GetIsStaticUser(string user)
        {
            return StaticUser[0] == user || StaticUser[1] == user;
        }

        /// <summary>
        /// Ritorna se il giorno è festivo, e nel caso lo fosse imposta se il compleanno è di mattina o pomeriggio
        /// </summary>
        /// <param name="chkHoliday"></param>
        /// <param name="chkWeekly"></param>
        /// <param name="chkMorning"></param>
        /// <param name="holidayDay"></param>
        /// <param name="isMorning"></param>
        public static void GetHolidayDayAndIsMorning(bool chkHoliday, bool chkWeekly, bool chkMorning, out bool holidayDay, out bool isMorning)
        {
            isMorning = false;
            holidayDay = GetIsHoliday();

            if (chkHoliday)
                holidayDay = true;
            if (chkWeekly)
                holidayDay = false;
            if (chkMorning)
                isMorning = true;

            if (holidayDay)
                isMorning = GetMessage(msgIsMorning, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        #region Is Holiday?
        /// <summary>
        /// Ritorna se è un giorno Festivo
        /// </summary>
        /// <returns></returns>
        private static bool GetIsHoliday()
        {
            var today = DateTime.Today;
            bool isWeekend = today.DayOfWeek == DayOfWeek.Saturday || today.DayOfWeek == DayOfWeek.Sunday;
            bool italianHoliday = ItalianHoliday(today);
            return isWeekend || italianHoliday;
        }

        /// <summary>
        /// Inserimento delle festività Italiane
        /// </summary>
        /// <param name="today"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Calcolo della Pascqua
        /// </summary>
        /// <param name="anno"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Ritorna se attualmente siamo nel pomeriggio
        /// </summary>
        /// <returns></returns>
        public static bool GetIsAfterNoon()
        {
            var noon = new TimeSpan(12, 0, 0);
            var dt = DateTime.Now;
            return (dt.TimeOfDay < noon);
        }

        /// <summary>
        /// Slitta gli elementi in e li ordina per alfebeto
        /// </summary>
        /// <param name="text"></param>
        /// <param name="split">Di default ;</param>
        /// <returns></returns>
        public static IOrderedEnumerable<string> SplitAndOrdeBy(string text, char split = ';')
        {
            return text.Split(split).OrderBy(u => u, StringComparer.CurrentCultureIgnoreCase);
        }

        /// <summary>
        /// Pulizia ed inserimento degli elementi nella ComboBox
        /// </summary>
        /// <param name="cmb"></param>
        /// <param name="items"></param>
        public static void ComboBoxItemsAdd(ComboBox cmb, IOrderedEnumerable<string> items)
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
        public static void ProcessStart(string programName, string argument)
        {
            if (!string.IsNullOrEmpty(argument))
                Process.Start(programName, argument);
        }

        #region Directory and Files
        /// <summary>
        /// Creazione della cartella
        /// </summary>
        /// <param name="dir"></param>
        public static void CreatedDirectory(string dir)
        {
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
        }

        /// <summary>
        /// Lettura intera del file di testo
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public static List<string> ReadFile(string file)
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
        /// Scrittura di una liena nel file
        /// </summary>
        /// <param name="file"></param>
        /// <param name="line"></param>
        /// <returns></returns>
        public static bool WriteOneLineInFile(string file, string line) { return WriteMoreLinesInFile(file, new List<string> { line }); }
        /// <summary>
        /// Scrittura di più liene nel file
        /// </summary>
        /// <param name="file"></param>
        /// <param name="lines"></param>
        /// <param name="useTitle"></param>
        /// <returns></returns>
        public static bool WriteMoreLinesInFile(string file, List<string> lines, bool useTitle = true)
        {
            var fileExists = File.Exists(file);

            try
            {
                using (StreamWriter sw = new StreamWriter(file, fileExists))
                {
                    if (!fileExists && useTitle)
                        sw.WriteLine(CsvTitle);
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
    }
}
