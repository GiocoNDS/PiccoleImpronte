using System;
using System.IO;
using System.Windows.Forms;

namespace PiccoleImpronte.Classes
{
    public class ClassBase
    {
        private string _accounting = "Contabilità", _fileAccountingYear;
        protected string  _appStartupPath, _dirAccounting, _dirAccountingOld, _dirAccountingDark,
                         _fileAccountingTitle, _fileAccounting, _fileAccountingDark,
                         _newItems, _user, _roomStr = "", _description = "";

        public string newLineForFile;

        #region Load
        public ClassBase()
        {
            _appStartupPath = Application.StartupPath;
            CreationFolders();
            CreationFils();
        }

        public ClassBase(string user)
        {
            _user = user;
            _appStartupPath = Application.StartupPath;
            CreationFolders();
            CreationFils();
        }
        private void CreationFolders()
        {
            _dirAccounting = Path.Combine(_appStartupPath, _accounting);
            if (!Directory.Exists(_dirAccounting))
                Directory.CreateDirectory(_dirAccounting);
            _dirAccountingOld = Path.Combine(_appStartupPath, _accounting, ".old");
            if (!Directory.Exists(_dirAccountingOld))
                Directory.CreateDirectory(_dirAccountingOld);
            DirectoryInfo folderAccountingOld = new DirectoryInfo(_dirAccountingOld);
            folderAccountingOld.Attributes |= FileAttributes.Hidden;

            _dirAccountingDark = Path.Combine(_appStartupPath, ".amd");
            if (!Directory.Exists(_dirAccountingDark))
                Directory.CreateDirectory(_dirAccountingDark);
            DirectoryInfo folderAccountingDark = new DirectoryInfo(_dirAccountingDark);
            folderAccountingDark.Attributes |= FileAttributes.Hidden;
        }
        private void CreationFils()
        {
            _fileAccountingTitle = DateTime.Now.ToString("yyyy-MM").Replace('-', '_');
            _fileAccountingYear = Path.Combine(_dirAccounting, $"{DateTime.Now.ToString("yyyy")}_{_accounting}.csv");
            _fileAccounting = Path.Combine(_dirAccounting, $"{_fileAccountingTitle}_{_accounting}.csv");
            _fileAccountingDark = Path.Combine(_dirAccountingDark, $"{_fileAccountingTitle}_{_accounting}.csv");
        }
        #endregion

        /// <summary>
        /// Riorna la cartella dove c'è la contabilità
        /// </summary>
        /// <returns>_dirAccounting</returns>
        public string GetFolder()
        {
            return _dirAccounting;
        }

        /// <summary>
        /// Riorna il file della contabilità
        /// </summary>
        /// <param name="Dark"></param>
        /// <returns>_fileAccounting or _fileAccountingDark</returns>
        public string GetFile(bool Dark = false)
        {
            if (!Dark)
                return _fileAccounting;
            return _fileAccountingDark;
        }

        #region Save Payment
        /// <summary>
        /// Inserimento di un nuovo pagamento 
        /// </summary>
        /// <returns></returns>
        public bool SaveNormalPayment()
        {
            Utility.CreatedDirectory(_dirAccounting);
            return Utility.WriteOneLineInFile(_fileAccounting, newLineForFile);
        }

        /// <summary>
        /// Inserimento di un nuovo pagamento fatto a nero
        /// </summary>
        /// <returns></returns>
        public bool SaveDarkPayment()
        {
            Utility.CreatedDirectory(_dirAccountingDark);
            return Utility.WriteOneLineInFile(_fileAccountingDark, newLineForFile);
        }

        /// <summary>
        /// Inserimento del mese precedente nel file della contabilità Annua
        /// </summary>
        /// <param name="fileAccountingPrev"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        public bool SaveAccountingYear(string fileAccountingPrev, int month)
        {
            decimal amount = 0;
            if (File.Exists(fileAccountingPrev))
            {
                //Reading File
                var lines = Utility.ReadFile(fileAccountingPrev);
                if (lines.Count == 0)
                    return false;
                //Amount
                foreach (var line in lines)
                {
                    if (line != Utility.CsvTitle)
                    {
                        var parts = line.Split(';');
                        try
                        {
                            amount += Convert.ToDecimal(parts[3]);
                        }
                        catch { }
                    }
                }
                // Insert Month-Accounting
                lines.Add("");
                lines.Add(string.Format(Utility.YearAccounting, DateTime.Now.ToString(Utility.ddMMyyyy), "", amount));
                Utility.WriteMoreLinesInFile(fileAccountingPrev, lines);
                // Insert last Month in General Accounting
                lines.Insert(0, Utility.CsvEnd);
                Utility.WriteMoreLinesInFile(_fileAccountingYear, lines);
                return true;
            }
            return false;
        }
        #endregion

        /// <summary>
        /// Creazione della nuova riga da contabilizzare
        /// </summary>
        /// <param name="type">Tipologia di pagamento"</param>
        /// <param name="note">Descrizione</param>
        /// <param name="amount">Importo</param>
        /// <param name="exit">Registrato da</param>
        public void SetNewLineForFile(string type, string note, decimal amount, bool exit = true)
        {
            if (exit)
                newLineForFile = string.Format(Utility.CsvLayout, DateTime.Now.ToString(Utility.ddMMyyyy), type, note, $"-{amount}", _user);
            else newLineForFile = string.Format(Utility.CsvLayout, DateTime.Now.ToString(Utility.ddMMyyyy), type, note, $"{amount}", _user);
        }

        /// <summary>
        /// Spostamento di tutti i file della contabilità vecchi
        /// </summary>
        /// <returns></returns>
        public bool MoveAllAccountingOldFiles()
        {
            var fileAccountingPrev = Path.Combine(_dirAccounting, $"{GetPreviousFile(out int month)}_{_accounting}.csv");
            try
            {
                string[] files = Directory.GetFiles(_dirAccounting, "*.csv");

                foreach (string file in files)
                {
                    if (file != _fileAccounting && file != _fileAccountingYear)
                    {
                        if (file != fileAccountingPrev)
                        {
                            var aux = file.Split('\\');
                            File.Move(file, Path.Combine(_dirAccountingOld, aux[aux.Length - 1]));
                        }
                        else
                        {
                            SaveAccountingYear(fileAccountingPrev, month);
                            var aux = file.Split('\\');
                            File.Move(file, Path.Combine(_dirAccountingOld, aux[aux.Length - 1]));
                        }
                    }
                }
                return true;
            }
            catch { }
            return false;
        }
        private string GetPreviousFile(out int month)
        {
            var year = DateTime.Now.Year;
            month = DateTime.Now.Month;
            if (month == 1)
            {
                year -= 1;
                month = 12;
            }
            else
            {
                month -= 1;
            }
            return $"{year}_{month.ToString("00")}";
        }
    }
}
