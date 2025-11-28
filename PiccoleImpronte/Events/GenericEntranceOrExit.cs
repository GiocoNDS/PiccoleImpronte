
using System.Windows.Forms;

namespace PiccoleImpronte.Events
{
    public class GenericEntranceOrExit : EventEntryBase
    {
        #region Constructor
        public GenericEntranceOrExit(Utility ut) : base(ut)
        {
        }
        #endregion

        /// <summary>
        /// Carica le tipologie di Entrate e Uscite nei menù a tendina
        /// </summary>
        /// <param name="cmbTypeOutflows"></param>
        /// <param name="cmbTypeRevenue"></param>
        public void LoadTypeOfExtraInputOrOutput(ComboBox cmbTypeOutflows, ComboBox cmbTypeRevenue)
        {
            var outflows = _ut.SplitAndOrdeBy(Properties.Settings.Default.Uscite);
            var revenue = _ut.SplitAndOrdeBy(Properties.Settings.Default.Entrate);
            _ut.ComboBoxItemsAdd(cmbTypeOutflows, outflows);
            _ut.ComboBoxItemsAdd(cmbTypeRevenue, revenue);
        }

        /// <summary>
        /// Inserimento del pagamento o entrata nella contabilità
        /// </summary>
        /// <param name="type"></param>
        /// <param name="note"></param>
        /// <param name="amount"></param>
        /// <param name="isExit"></param>
        public void NewEntranceOrExit(string type, string note, decimal amount, string msg, bool isExit)
        {
            if (amount > 0)
            {
                if (!string.IsNullOrEmpty(type))
                {
                    SetNewLineForFile(type, note, amount, isExit);
                    NewNormalPayment();
                    MessageBox.Show(string.Format(Translate.msgInsertOk, msg), Translate.msgTitle_Information, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else _ut.GetMessage(Translate.msgCategoryNotSelected, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else _ut.GetMessage(Translate.msgAmountIs0, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}