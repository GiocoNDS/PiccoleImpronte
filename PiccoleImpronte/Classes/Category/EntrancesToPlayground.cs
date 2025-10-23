namespace PiccoleImpronte.Classes
{
    public class EntrancesToPlayground : ClassBase
    {
        private int _package;

        public EntrancesToPlayground(string user):base(user) 
        {
            _package = Properties.Settings.Default.ParcoGiochi_Pacchetti;
        }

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
                        _roomStr = Utility.PlayGround;
                    }
                    break;
                case TypeOfEntrancesToPlayground.IncrementedHoliday:
                    {
                        amount = Properties.Settings.Default.ParcoGiochi_IngressoSingolo_Festivo;
                        _roomStr = Utility.PlayGround;
                    }
                    break;
                case TypeOfEntrancesToPlayground.PackageWeekly:
                    {
                        amount = Properties.Settings.Default.ParcoGiochi_IngressoSingolo_Settimanale;
                        _roomStr = $"{Utility.Packet} {Utility.PlayGround}";
                    }
                    break;
                case TypeOfEntrancesToPlayground.PackageHoliday:
                    {
                        amount = Properties.Settings.Default.ParcoGiochi_IngressoSingolo_Festivo;
                        _roomStr = $"{Utility.Packet} {Utility.PlayGround}";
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
    }
}
