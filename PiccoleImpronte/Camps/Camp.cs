using PiccoleImpronteCentri;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace PiccoleImpronte.Camps
{
    public class Camp
    {
        private TypeOfCamps _campType;
        private string _configurartionFile;

        public List<Child> Children { get; set; } = new List<Child>();
        public List<DateTime> Days { get; set; } = new List<DateTime>();

        public double Canteen { get; set; }
        public double Deposit { get; set; }

        public double CostForWeekMorning { get; set; }
        public double CostForWeekLunch { get; set; }
        public double CostForWeekDay { get; set; }
        public double CostForOneDayMorning { get; set; }
        public double CostForOneDayLunch { get; set; }
        public double CostForWeekOneDay { get; set; }

        public double DiscountTwoWeek { get; set; }
        public double DiscountThreeWeek { get; set; }
        public double DiscountFourWeek { get; set; }
        public double DiscountParent { get; set; }

        #region Constructor
        public Camp(TypeOfCamps type)
        {
            _campType = type;
            _configurartionFile = Path.Combine(Application.StartupPath, $"{DateTime.Now.Year}_Centro{type}.ini");
        }
        #endregion

        #region Private
        private void CreatingPresenceButton()
        {

        }
        #endregion

        #region Public
        public static List<DateTime> GetNumberOfDay(DateTime startDate, DateTime endDate)
        {
            List<DateTime> days = new List<DateTime>();
            while (startDate <= endDate)
            {
                days.Add(startDate);
                startDate = startDate.AddDays(1);
            }
            return days;
        }
        
        public bool ReadFiles()
        {
            if (!File.Exists(_configurartionFile))
                return false;
            StreamReader sr = new StreamReader(_configurartionFile);
            List<string> strs = new List<string>();
            while (sr.Peek() >= 0)
            {
                var str = sr.ReadLine();
                if (str.Contains("Days_"))
                {
                    var day = str.Split(':');
                    Days.Add(Convert.ToDateTime(day[1].Trim()));
                    strs.Add(str);
                }
            }

            sr.Close();
            return true;
        }
        
        public DataGridView GenerateCampTable()
        {
            var dgwWinter = new DataGridView();
            dgwWinter.Dock = DockStyle.Fill;
            dgwWinter.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgwWinter.AllowUserToAddRows = false;

            // Colonne testuali
            dgwWinter.Columns.Add("Numero", "Numero");
            dgwWinter.Columns.Add("NomeCognome", "Nome e Cognome");
            dgwWinter.Columns.Add("Eta", "Età");
            dgwWinter.Columns.Add("FratelloOSorella", "Fratello o Sorella");

            // Colonne con bottoni
            var presenzaGiornaliera = new DataGridViewButtonColumn();
            presenzaGiornaliera.Name = "PresenzaGiornaliera";
            presenzaGiornaliera.HeaderText = "Presenza Giornaliera";
            presenzaGiornaliera.Text = "Presente";
            presenzaGiornaliera.UseColumnTextForButtonValue = true;
            dgwWinter.Columns.Add(presenzaGiornaliera);

            var presenzaPranzo = new DataGridViewButtonColumn();
            presenzaPranzo.Name = "PresenzaPranzo";
            presenzaPranzo.HeaderText = "Presenza al Pranzo";
            presenzaPranzo.Text = "Pranzo";
            presenzaPranzo.UseColumnTextForButtonValue = true;
            dgwWinter.Columns.Add(presenzaPranzo);

            // Colonne numeriche
            dgwWinter.Columns.Add("PrezzoMensa", "Prezzo Mensa");
            dgwWinter.Columns.Add("PrezzoTotale", "Prezzo Mensa + Ingresso");

            // Gestione click sui bottoni
            dgwWinter.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    if (dgwWinter.Columns[e.ColumnIndex].Name == "PresenzaGiornaliera")
                    {
                        MessageBox.Show("Presenza giornaliera registrata!");
                    }
                    else if (dgwWinter.Columns[e.ColumnIndex].Name == "PresenzaPranzo")
                    {
                        MessageBox.Show("Presenza al pranzo registrata!");
                    }
                }
            };

            return dgwWinter;
        }

        public void SaveConfiguration(DateTime dtStart, DateTime dtEnd, double canteen, double deposit,
                                        double costForWeekMorning, double costForWeekLunch, double costForWeekDay,
                                        double costForOneDayMorning, double costForOneDayLunch, double costForWeekOneDay,
                                        double discountTwoWeek, double discountThreeWeek, double discountFourWeek,
                                        double discountParent)
        {
            if (File.Exists(_configurartionFile))
                File.Delete(_configurartionFile);
            var days = GetNumberOfDay(dtStart, dtEnd);
            StreamWriter sw = new StreamWriter(_configurartionFile);
            sw.WriteLine($"[Configuration {_campType}]");
            sw.WriteLine($"{nameof(Days)} : {days.Count}");
            for (int i = 0; i < days.Count; i++)
            {
                if (days[i].DayOfWeek != DayOfWeek.Saturday && days[i].DayOfWeek != DayOfWeek.Sunday)
                    sw.WriteLine($"{nameof(Days)}_{i} : {days[i].ToString("dd-MM-yyyy")}");
            }
            sw.WriteLine($"{nameof(Canteen)} : {canteen}");
            sw.WriteLine($"{nameof(Deposit)} : {deposit}");
            sw.WriteLine($"{nameof(CostForWeekMorning)} : {costForWeekMorning}");
            sw.WriteLine($"{nameof(CostForWeekLunch)} : {costForWeekLunch}");
            sw.WriteLine($"{nameof(CostForWeekDay)} : {costForWeekDay}");
            sw.WriteLine($"{nameof(CostForOneDayMorning)} : {costForOneDayMorning}");
            sw.WriteLine($"{nameof(CostForOneDayLunch)} : {costForOneDayLunch}");
            sw.WriteLine($"{nameof(CostForWeekOneDay)} : {costForWeekOneDay}");
            sw.WriteLine($"{nameof(DiscountTwoWeek)} : {discountTwoWeek}");
            sw.WriteLine($"{nameof(DiscountThreeWeek)}  : {discountThreeWeek}");
            sw.WriteLine($"{nameof(DiscountFourWeek)} : {discountFourWeek}");
            sw.WriteLine($"{nameof(DiscountParent)} : {discountParent}");
            sw.Close();
        }
        #endregion
    }
}
