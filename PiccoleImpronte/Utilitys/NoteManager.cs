using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PiccoleImpronte
{
    public class NoteManager
    {
        private Utility _ut;
        private List<string> _notes;
        private bool _notesChange = false, _notesLoading;
        private TextBox txt;
        private Timer tmrNotesSave;

        public NoteManager(Utility ut, TextBox txtGeneralNotes)
        {
            _ut = ut;
            txt = txtGeneralNotes;
            LoadNotes();
            tmrNotesSave = new Timer();
            tmrNotesSave.Interval = 1000;
            tmrNotesSave.Tick += new EventHandler(tmrNotesSave_Tick);
            tmrNotesSave.Start();
            txtGeneralNotes.TextChanged += new EventHandler(txtGeneralNotes_TextChanged);
        }

        private void LoadNotes()
        {
            _notesLoading = true;
            _notes = _ut.ReadFile(_ut.fileNotes);
            foreach (var note in _notes)
            {
                txt.Text += $"{note}{Environment.NewLine}";
            }
            _notesLoading = false;
        }

        private void txtGeneralNotes_TextChanged(object sender, EventArgs e)
        {
            if (!_notesLoading)
            {
                var notes = new List<string>(txt.Lines);
                if (!_notes.SequenceEqual(notes))
                {
                    _notes = notes;
                    _notesChange = true;
                }
            }
        }

        private void tmrNotesSave_Tick(object sender, EventArgs e) 
        {
            if (_notesChange)
            {
                File.Delete(_ut.fileNotes);
                _notesChange = !_ut.WriteMoreLinesInFile(_ut.fileNotes, _notes, false);
            }
        }

        public void TimerStop()
        {
            tmrNotesSave.Stop();
        }
    }
}
