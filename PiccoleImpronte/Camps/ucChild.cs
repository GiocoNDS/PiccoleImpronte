using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PiccoleImpronte.Camps
{
    public partial class ucChild : UserControl
    {
        private Camp _camp;
        private List<CheckBox> _chkPrenotations = new List<CheckBox>();
        private List<Button> _btnSetWeeks = new List<Button>();

        public ucChild(Camp camp)
        {
            InitializeComponent();
            _camp = camp;
            LoadChildern();
            LoadButtonDays();
        }

        private void LoadChildern()
        {
            cmbSiblingOf.Items.Clear();
            foreach (var child in _camp.Children)
            {
                cmbSiblingOf.Items.Add($"{child.LastName} {child.FirstName}");
            }
        }

        private void LoadButtonDays()
        {
            bool colWhite = false;
            var tlp = new TableLayoutPanel();
            tlp.Dock = DockStyle.Fill;
            tlp.ColumnCount = 8;
            tlp.RowCount = _camp.Days.Count / 5;
            InsertTitleOfTable(tlp);
            int col = 0, row = 1;
            for (int i = 0; i < _camp.Days.Count; i++)
            {
                var chk = new CheckBox()
                {
                    Name = $"chkCol{col}Row{row}",
                    Text = _camp.Days[i].ToString("dd/MM"),
                    Dock = DockStyle.Fill,
                    BackColor = SetColor(_camp.Days[i].DayOfWeek, ref col),
                };
                _chkPrenotations.Add(chk);
                tlp.Controls.Add(chk, col, row);
                col++;
                if (col >= 5)
                {
                    var r = row + 1;
                    var btn = new Button()
                    {
                        Name = $"btnWeek_{row}",
                        Text = $"Set. {r}",
                        Dock = DockStyle.Fill,
                    };
                    btn.Click += new EventHandler(btnWeek_Click);
                    _btnSetWeeks.Add(btn);
                    tlp.Controls.Add(btn, 7, row);
                    col = 0;
                    row++;
                    colWhite = true;
                }
            }
            grpDays.Controls.Add(tlp);
        }
        
        private Color SetColor(DayOfWeek day, ref int col)
        {
            switch (day)
            {
                case DayOfWeek.Monday: col = 0; return Color.White;
                case DayOfWeek.Tuesday: col = 1; return Color.Gray;
                case DayOfWeek.Wednesday: col = 2; return Color.White;
                case DayOfWeek.Thursday: col = 3; return Color.Gray;
                case DayOfWeek.Friday: col = 4; return Color.White;
            }
            return Color.White;
        }
        private Color SetColor(ref bool colWhite)
        {
            if (colWhite)
            {
                colWhite = false;
                return Color.White;
            }
            else
            {
                colWhite = true;
                return Color.Gray;
            }

        }
        
        private void InsertTitleOfTable(TableLayoutPanel tlp)
        {
            var lbls = new List<Label>();
            for (int i = 0; i < 5; i++)
            {
                lbls.Add(new Label()
                {
                    Name = $"lblDay_{i}",
                    Dock = DockStyle.Fill,
                });
                tlp.Controls.Add(lbls[i], i, 0);
            }
            lbls[0].Text = " Lunidì  ";
            lbls[1].Text = " Martedì ";
            lbls[2].Text = " Mercoldì";
            lbls[3].Text = " Giovedì ";
            lbls[4].Text = " Venerdì ";

            var lbl = new Label()
            {
                Name = "lblWeek",
                Text = "Intera settimana",
                Dock = DockStyle.Fill,
            };
            tlp.SetColumnSpan(lbl, 2);
            tlp.Controls.Add(lbl, 6, 0);

        }
        
        private void btnWeek_Click(object sender, EventArgs e)
        {
            var clickedButton = sender as Button;
            if (clickedButton != null)
            {
                var nome = clickedButton.Name.Split('_');
                var row = Convert.ToInt32(nome[1]);
                foreach (var chk in _chkPrenotations)
                {
                    if (chk.Name.Contains($"Row{row}"))
                        chk.Checked = true;
                }
            }
        }

        private void chkSiblingOf_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkSiblingOf.Checked)
                cmbSiblingOf.Text = "";
            cmbSiblingOf.Visible = chkSiblingOf.Checked;
        }
    }
}
