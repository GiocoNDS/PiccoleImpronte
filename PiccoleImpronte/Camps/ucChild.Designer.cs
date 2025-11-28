namespace PiccoleImpronte.Camps
{
    partial class ucChild
    {
        /// <summary> 
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione componenti

        /// <summary> 
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare 
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.numAge = new System.Windows.Forms.NumericUpDown();
            this.chkSiblingOf = new System.Windows.Forms.CheckBox();
            this.cmbSiblingOf = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.grpDays = new System.Windows.Forms.GroupBox();
            this.pnlDays = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.grpDays.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(5, 5);
            this.label1.Margin = new System.Windows.Forms.Padding(5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nome:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(5, 40);
            this.label2.Margin = new System.Windows.Forms.Padding(5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Cognome:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(5, 75);
            this.label3.Margin = new System.Windows.Forms.Padding(5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Età:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFirstName
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.txtFirstName, 2);
            this.txtFirstName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFirstName.Location = new System.Drawing.Point(115, 5);
            this.txtFirstName.Margin = new System.Windows.Forms.Padding(5);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(311, 26);
            this.txtFirstName.TabIndex = 3;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txtLastName
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.txtLastName, 2);
            this.txtLastName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLastName.Location = new System.Drawing.Point(115, 40);
            this.txtLastName.Margin = new System.Windows.Forms.Padding(5);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(311, 26);
            this.txtLastName.TabIndex = 5;
            // 
            // numAge
            // 
            this.numAge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numAge.Location = new System.Drawing.Point(115, 75);
            this.numAge.Margin = new System.Windows.Forms.Padding(5);
            this.numAge.Maximum = new decimal(new int[] {
            16,
            0,
            0,
            0});
            this.numAge.Name = "numAge";
            this.numAge.Size = new System.Drawing.Size(60, 26);
            this.numAge.TabIndex = 6;
            // 
            // chkSiblingOf
            // 
            this.chkSiblingOf.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.chkSiblingOf, 2);
            this.chkSiblingOf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkSiblingOf.Location = new System.Drawing.Point(5, 223);
            this.chkSiblingOf.Margin = new System.Windows.Forms.Padding(5);
            this.chkSiblingOf.Name = "chkSiblingOf";
            this.chkSiblingOf.Size = new System.Drawing.Size(170, 25);
            this.chkSiblingOf.TabIndex = 7;
            this.chkSiblingOf.Text = "Ha fratelli o sorelle?";
            this.chkSiblingOf.UseVisualStyleBackColor = true;
            this.chkSiblingOf.CheckedChanged += new System.EventHandler(this.chkSiblingOf_CheckedChanged);
            // 
            // cmbSiblingOf
            // 
            this.cmbSiblingOf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbSiblingOf.FormattingEnabled = true;
            this.cmbSiblingOf.Location = new System.Drawing.Point(185, 223);
            this.cmbSiblingOf.Margin = new System.Windows.Forms.Padding(5);
            this.cmbSiblingOf.Name = "cmbSiblingOf";
            this.cmbSiblingOf.Size = new System.Drawing.Size(241, 28);
            this.cmbSiblingOf.TabIndex = 8;
            this.cmbSiblingOf.Visible = false;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpDays, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.numAge, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.cmbSiblingOf, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.txtFirstName, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.chkSiblingOf, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtLastName, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(431, 253);
            this.tableLayoutPanel1.TabIndex = 9;
            // 
            // grpDays
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.grpDays, 3);
            this.grpDays.Controls.Add(this.pnlDays);
            this.grpDays.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDays.Location = new System.Drawing.Point(3, 108);
            this.grpDays.Name = "grpDays";
            this.grpDays.Size = new System.Drawing.Size(425, 107);
            this.grpDays.TabIndex = 10;
            this.grpDays.TabStop = false;
            this.grpDays.Text = "Giorni";
            // 
            // pnlDays
            // 
            this.pnlDays.AutoScroll = true;
            this.pnlDays.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDays.Location = new System.Drawing.Point(3, 22);
            this.pnlDays.Name = "pnlDays";
            this.pnlDays.Size = new System.Drawing.Size(419, 82);
            this.pnlDays.TabIndex = 0;
            // 
            // ucChild
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ucChild";
            this.Size = new System.Drawing.Size(431, 253);
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.grpDays.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.NumericUpDown numAge;
        private System.Windows.Forms.CheckBox chkSiblingOf;
        private System.Windows.Forms.ComboBox cmbSiblingOf;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox grpDays;
        private System.Windows.Forms.Panel pnlDays;
    }
}
