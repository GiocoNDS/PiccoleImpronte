namespace PiccoleImpronte
{
    public class Translate
    {
        public static string accounting = "Contabilità",
                            csv = ".csv";

        public static string empty = "";
        public static string ProgramName = "excel.exe", 
                            FolderName = "explorer.exe",
                            ddMMyyyy = "dd/MM/yyyy", 
                            Deposit = "Caparra", 
                            Payment = "Saldo",
                            frmLayout = "Compleanno {0} {1}\nTelefono: {2}\n\nExtra: {3}-{4}", 
                            lblText_lblUser = "Ciao {0}!",
                            CsvTitle = "Giorno;Tipologia;Descrizione;Importo;Registrato da",
                            CsvEnd = "------;---------;----------;-------;--------------", 
                            CsvLayout = "{0};{1};{2};{3};{4}",
                            FileIsOpened = "Verifica che il file della contabilità non si a aperto.\nNel caso chiudilo e salva nuovamente.",
                            YearAccounting = "{0};;Saldo fine mese{1};{2};";
      
        public static string Birthday = "Compleanno", 
                            ExtraTime = "Tempo extra", 
                            ExtraCleaning = "Pulizia della sala",
                            RoomNameGold = "Sala Oro", 
                            RoomNameSilver = "Sala Argento", 
                            RoomNameTwoRoom = "2 Sale", 
                            RoomNameExclusive = "Esclusiva",
                            TitleBirthday = "Giorno del compleanno;Nome;Cognome;Telefono;Prenotazione;Orario;Tempo Extra;Pulizia;Saldo;Numero Bimbi;Contabilizato";

        public static string ucEventNumOfChildren = "Ingressi liberi {0}";
    
        public static string PlayGround = "Parco giochi", 
                            Packet = "Pacchetto";

        public static string Exit = "Uscita", 
                            Entrance = "Entrata";

        public static string msgTitle_Error = "Error", 
                            msg_ErrorText = "Errore: {0}",
                            msgCategoryNotSelected = "Nessuna categoria selezionata",
                            msgEmptyUserData = "Dati anagrafici mancanti",
                            msgAmountIs0 = "Importo è 0€",
                            msgStaticUser = "Questo utente {0} non può essere rimosso essendo la proprietaria",
                            msgUserWrong = "L'utente scelto non è valido. {0} non è presente.",
                            msgHaventCalculatedAmount = "Non è stata calcolata nessuna caparra per il compleanno",
                            msgInsertNotOk = "Salvataggio non eseguito", 
                            msgNotHolidayDayToExclusive = "Non si può prendere il parco in esclusiva durante la settimana.";

        public static string msgTitle_Information = "Information",
                             msgInsertOk = "{0} inserito",
                             msgIsMorning = "Il compleanno è per un giorno festivo del mattino?",
                             msgWhereAreSure = "Sei certa-o di voler procedere con l'inserimento di questo pagamento?\nImporto di {0}€";
    }
}
