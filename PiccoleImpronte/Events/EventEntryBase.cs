using System;
using System.IO;

namespace PiccoleImpronte.Events
{
    public class EventEntryBase
    {
        public Utility _ut {get; private set;}
            
        private string _accounting = "Contabilità", _fileAccountingYear;
        protected string _newItems, _user, _roomStr = "", _description = "";

        public string newLineForFile { get; set; }

        #region Constructor
        public EventEntryBase(Utility ut)
        {
            _ut = ut;
        }
        #endregion

        #region Private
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
        #endregion

        #region Public



        #region Save Payment
        /// <summary>
        /// Inserimento di un nuovo pagamento 
        /// </summary>
        /// <returns></returns>
        public bool SaveNormalPayment()
        {
            return _ut.WriteOneLineInFile(_ut.fileAccounting, newLineForFile);
        }

        /// <summary>
        /// Inserimento di un nuovo pagamento fatto a nero
        /// </summary>
        /// <returns></returns>
        public bool SaveDarkPayment()
        {
            return _ut.WriteOneLineInFile(_ut.fileAccountingDark, newLineForFile);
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
                var lines = _ut.ReadFile(fileAccountingPrev);
                if (lines.Count == 0)
                    return false;
                //Amount
                foreach (var line in lines)
                {
                    if (line != Translate.CsvTitle)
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
                lines.Add(string.Format(Translate.YearAccounting, DateTime.Now.ToString(Translate.ddMMyyyy), "", amount));
                _ut.WriteMoreLinesInFile(fileAccountingPrev, lines);
                // Insert last Month in General Accounting
                lines.Insert(0, Translate.CsvEnd);
                _ut.WriteMoreLinesInFile(_fileAccountingYear, lines);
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
        /// <param name="isExit">Registrato da</param>
        public void SetNewLineForFile(string type, string note, decimal amount, bool isExit = true)
        {
            if (isExit)
                newLineForFile = string.Format(Translate.CsvLayout, DateTime.Now.ToString(Translate.ddMMyyyy), type, note, $"-{amount}", _user);
            else newLineForFile = string.Format(Translate.CsvLayout, DateTime.Now.ToString(Translate.ddMMyyyy), type, note, $"{amount}", _user);
        }

        /// <summary>
        /// Spostamento di tutti i file della contabilità vecchi
        /// </summary>
        /// <returns></returns>
        public bool MoveAllAccountingOldFiles()
        {
            var fileAccountingPrev = Path.Combine(_ut.dirAccounting, $"{GetPreviousFile(out int month)}_{_accounting}.csv");
            try
            {
                string[] files = Directory.GetFiles(_ut.dirAccounting, "*.csv");

                foreach (string file in files)
                {
                    if (file != _ut.fileAccounting && file != _fileAccountingYear)
                    {
                        if (file != fileAccountingPrev)
                        {
                            var aux = file.Split('\\');
                            File.Move(file, Path.Combine(_ut.dirAccountingOld, aux[aux.Length - 1]));
                        }
                        else
                        {
                            SaveAccountingYear(fileAccountingPrev, month);
                            var aux = file.Split('\\');
                            File.Move(file, Path.Combine(_ut.dirAccountingOld, aux[aux.Length - 1]));
                        }
                    }
                }
                return true;
            }
            catch { }
            return false;
        }
        #endregion
    }
}
