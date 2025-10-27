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
        #endregion

        #region Public
        /// <summary>
        /// Calcolo della tariffa dell'ingresso
        /// </summary>
        /// <param name="typeOfEntrancesToPlayground"></param>
        /// <param name="isPackage"></param>
        /// <returns></returns>
        public decimal InsertEntrancesToPlayground(TypeOfEntrancesToPlayground typeOfEntrancesToPlayground, bool isPackage = false)
        {
            decimal amount = 0;
            switch (typeOfEntrancesToPlayground)
            {
                case TypeOfEntrancesToPlayground.IncrementedWeekly:
                    {
                        amount = Properties.Settings.Default.ParcoGiochi_IngressoSingolo_Settimanale;
                        _roomStr = Translate.PlayGround;
                    }
                    break;
                case TypeOfEntrancesToPlayground.IncrementedHoliday:
                    {
                        amount = Properties.Settings.Default.ParcoGiochi_IngressoSingolo_Festivo;
                        _roomStr = Translate.PlayGround;
                    }
                    break;
                case TypeOfEntrancesToPlayground.PackageWeekly:
                    {
                        amount = Properties.Settings.Default.ParcoGiochi_IngressoSingolo_Settimanale;
                        _roomStr = $"{Translate.Packet} {Translate.PlayGround}";
                    }
                    break;
                case TypeOfEntrancesToPlayground.PackageHoliday:
                    {
                        amount = Properties.Settings.Default.ParcoGiochi_IngressoSingolo_Festivo;
                        _roomStr = $"{Translate.Packet} {Translate.PlayGround}";
                    }
                    break;
            }
            if (isPackage)
                amount *= _package;
            return amount;
        }

        /// <summary>
        /// Inserimento del nuovo Ingresso al Parcogiochi
        /// </summary>
        /// <param name="amount"></param>
        public void SetNewLineForFile(decimal amount)
        {
            SetNewLineForFile(_roomStr, _description, amount, false);
        }
        #endregion
    }
}
