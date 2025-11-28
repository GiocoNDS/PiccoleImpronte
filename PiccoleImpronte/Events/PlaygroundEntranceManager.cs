using System.Windows.Forms;

namespace PiccoleImpronte.Events
{
    public class PlaygroundEntranceManager : EventEntryBase
    {
        private int _package;

        #region Constructor
        public PlaygroundEntranceManager(Utility ut) : base(ut)
        {
            _package = Properties.Settings.Default.ParcoGiochi_Pacchetti;
        }
        #endregion

        #region Private
        // Verifica la validità dei dati
        private bool ValidateAndSavePlayground(decimal amount, bool incrementedWeekly, bool incrementedHoliday, bool packageWeekly, bool packageHoliday)
        {
            if (amount != 0)
            {
                if (incrementedWeekly || incrementedHoliday || packageWeekly || packageHoliday)
                {
                    SetNewLineForFile(_roomStr, _description, amount, false);
                    return true;
                }
                else _ut.GetMessage(Translate.msgCategoryNotSelected, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else _ut.GetMessage(Translate.msgAmountIs0, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        #endregion

        #region Public
        /// <summary>
        /// Calcolo della tariffa dell'ingresso
        /// </summary>
        /// <param name="typeOfEntrancesToPlayground"></param>
        /// <param name="isPackage"></param>
        /// <returns></returns>
        public decimal GetAmountToEntrancesToPlayground(bool isHoliday, bool isPackage = false)
        {
            decimal amount = 0;
            if (isHoliday)
            {
                if (isPackage)
                {
                    amount = Properties.Settings.Default.ParcoGiochi_IngressoSingolo_Festivo * _package;
                    _roomStr = $"{Translate.Packet} {Translate.PlayGround}";
                }
                else
                {
                    amount = Properties.Settings.Default.ParcoGiochi_IngressoSingolo_Festivo;
                    _roomStr = Translate.PlayGround;
                }
            }
            else
            {
                if (isPackage)
                {
                    amount = Properties.Settings.Default.ParcoGiochi_IngressoSingolo_Settimanale * _package;
                    _roomStr = $"{Translate.Packet} {Translate.PlayGround}";
                }
                else
                {
                    amount = Properties.Settings.Default.ParcoGiochi_IngressoSingolo_Settimanale;
                    _roomStr = Translate.PlayGround;
                }
            }
            return amount;
        }

        /// <summary>
        /// Nuovo pagamento per il Parco Giochi
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="incrementedWeekly"></param>
        /// <param name="incrementedHoliday"></param>
        /// <param name="packageWeekly"></param>
        /// <param name="packageHoliday"></param>
        /// <param name="dark"></param>
        /// <returns></returns>
        public bool NewPaymentToPlayground(decimal amount, bool incrementedWeekly, bool incrementedHoliday, bool packageWeekly, bool packageHoliday, bool dark = false)
        {
            var payOk = false;
            if (ValidateAndSavePlayground(amount, incrementedWeekly, incrementedHoliday, packageWeekly, packageHoliday))
            {
                if (payOk)
                {
                    if (_ut.GetMessage(string.Format(Translate.msgWhereAreSure, amount), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        payOk = NewDarkPayment(); 
                }
                else
                    payOk = NewNormalPayment();
            }
            return payOk;
        }
        #endregion
    }
}