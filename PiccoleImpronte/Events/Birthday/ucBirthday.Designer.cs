namespace PiccoleImpronte.Events.Birthday
{
    partial class ucBirthday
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
            this.pnlBirthday = new System.Windows.Forms.Panel();
            this.grpPayBirthday = new System.Windows.Forms.GroupBox();
            this.btnPayParkDark = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnPayPark = new System.Windows.Forms.Button();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.ckbFoodInPlaygroung = new System.Windows.Forms.CheckBox();
            this.lblBillingData = new System.Windows.Forms.Label();
            this.ckbUsedScotch = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ckbDirtyOnTheGround = new System.Windows.Forms.CheckBox();
            this.numCildren = new System.Windows.Forms.NumericUpDown();
            this.pnlBirthday.SuspendLayout();
            this.grpPayBirthday.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCildren)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBirthday
            // 
            this.pnlBirthday.Controls.Add(this.grpPayBirthday);
            this.pnlBirthday.Controls.Add(this.ckbFoodInPlaygroung);
            this.pnlBirthday.Controls.Add(this.lblBillingData);
            this.pnlBirthday.Controls.Add(this.ckbUsedScotch);
            this.pnlBirthday.Controls.Add(this.label1);
            this.pnlBirthday.Controls.Add(this.ckbDirtyOnTheGround);
            this.pnlBirthday.Controls.Add(this.numCildren);
            this.pnlBirthday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBirthday.Location = new System.Drawing.Point(0, 0);
            this.pnlBirthday.Margin = new System.Windows.Forms.Padding(5);
            this.pnlBirthday.Name = "pnlBirthday";
            this.pnlBirthday.Size = new System.Drawing.Size(370, 260);
            this.pnlBirthday.TabIndex = 22;
            // 
            // grpPayBirthday
            // 
            this.grpPayBirthday.Controls.Add(this.btnPayParkDark);
            this.grpPayBirthday.Controls.Add(this.label2);
            this.grpPayBirthday.Controls.Add(this.btnPayPark);
            this.grpPayBirthday.Controls.Add(this.numAmount);
            this.grpPayBirthday.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPayBirthday.Location = new System.Drawing.Point(229, 115);
            this.grpPayBirthday.Margin = new System.Windows.Forms.Padding(5);
            this.grpPayBirthday.Name = "grpPayBirthday";
            this.grpPayBirthday.Padding = new System.Windows.Forms.Padding(5);
            this.grpPayBirthday.Size = new System.Drawing.Size(136, 140);
            this.grpPayBirthday.TabIndex = 20;
            this.grpPayBirthday.TabStop = false;
            this.grpPayBirthday.Text = "Importo";
            // 
            // btnPayParkDark
            // 
            this.btnPayParkDark.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayParkDark.Location = new System.Drawing.Point(10, 106);
            this.btnPayParkDark.Margin = new System.Windows.Forms.Padding(12);
            this.btnPayParkDark.Name = "btnPayParkDark";
            this.btnPayParkDark.Size = new System.Drawing.Size(115, 28);
            this.btnPayParkDark.TabIndex = 9;
            this.btnPayParkDark.Text = "Silvia";
            this.btnPayParkDark.UseVisualStyleBackColor = true;
            this.btnPayParkDark.Click += new System.EventHandler(this.btnPayParkDark_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(105, 34);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 29);
            this.label2.TabIndex = 8;
            this.label2.Text = "€";
            // 
            // btnPayPark
            // 
            this.btnPayPark.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayPark.Location = new System.Drawing.Point(10, 70);
            this.btnPayPark.Margin = new System.Windows.Forms.Padding(12);
            this.btnPayPark.Name = "btnPayPark";
            this.btnPayPark.Size = new System.Drawing.Size(115, 28);
            this.btnPayPark.TabIndex = 6;
            this.btnPayPark.Text = "Aggiungi";
            this.btnPayPark.UseVisualStyleBackColor = true;
            this.btnPayPark.Click += new System.EventHandler(this.btnPayPark_Click);
            // 
            // numAmount
            // 
            this.numAmount.DecimalPlaces = 2;
            this.numAmount.Location = new System.Drawing.Point(10, 32);
            this.numAmount.Margin = new System.Windows.Forms.Padding(5);
            this.numAmount.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            131072});
            this.numAmount.Name = "numAmount";
            this.numAmount.Size = new System.Drawing.Size(85, 34);
            this.numAmount.TabIndex = 7;
            this.numAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ckbFoodInPlaygroung
            // 
            this.ckbFoodInPlaygroung.AutoSize = true;
            this.ckbFoodInPlaygroung.Location = new System.Drawing.Point(5, 177);
            this.ckbFoodInPlaygroung.Margin = new System.Windows.Forms.Padding(5);
            this.ckbFoodInPlaygroung.Name = "ckbFoodInPlaygroung";
            this.ckbFoodInPlaygroung.Size = new System.Drawing.Size(194, 33);
            this.ckbFoodInPlaygroung.TabIndex = 19;
            this.ckbFoodInPlaygroung.Text = "Cibo nel Parco";
            this.ckbFoodInPlaygroung.UseVisualStyleBackColor = true;
            this.ckbFoodInPlaygroung.CheckedChanged += new System.EventHandler(this.ckbFoodInPlaygroung_CheckedChanged);
            // 
            // lblBillingData
            // 
            this.lblBillingData.AutoSize = true;
            this.lblBillingData.Location = new System.Drawing.Point(21, 4);
            this.lblBillingData.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblBillingData.Name = "lblBillingData";
            this.lblBillingData.Size = new System.Drawing.Size(322, 116);
            this.lblBillingData.TabIndex = 14;
            this.lblBillingData.Text = "Compliano a nome di {0} {1} \r\nNumero di telefono: {2}\r\n\r\nExtra: {3}-{4}";
            // 
            // ckbUsedScotch
            // 
            this.ckbUsedScotch.AutoSize = true;
            this.ckbUsedScotch.Location = new System.Drawing.Point(5, 149);
            this.ckbUsedScotch.Margin = new System.Windows.Forms.Padding(5);
            this.ckbUsedScotch.Name = "ckbUsedScotch";
            this.ckbUsedScotch.Size = new System.Drawing.Size(217, 33);
            this.ckbUsedScotch.TabIndex = 18;
            this.ckbUsedScotch.Text = "Uso dello Scotch";
            this.ckbUsedScotch.UseVisualStyleBackColor = true;
            this.ckbUsedScotch.CheckedChanged += new System.EventHandler(this.ckbUsedScotch_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(76, 210);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 29);
            this.label1.TabIndex = 15;
            this.label1.Text = "n° Bambini";
            // 
            // ckbDirtyOnTheGround
            // 
            this.ckbDirtyOnTheGround.AutoSize = true;
            this.ckbDirtyOnTheGround.Location = new System.Drawing.Point(5, 122);
            this.ckbDirtyOnTheGround.Margin = new System.Windows.Forms.Padding(5);
            this.ckbDirtyOnTheGround.Name = "ckbDirtyOnTheGround";
            this.ckbDirtyOnTheGround.Size = new System.Drawing.Size(220, 33);
            this.ckbDirtyOnTheGround.TabIndex = 17;
            this.ckbDirtyOnTheGround.Text = "Sporco per Terra";
            this.ckbDirtyOnTheGround.UseVisualStyleBackColor = true;
            this.ckbDirtyOnTheGround.CheckedChanged += new System.EventHandler(this.ckbDirtyOnTheGround_CheckedChanged);
            // 
            // numCildren
            // 
            this.numCildren.Location = new System.Drawing.Point(25, 208);
            this.numCildren.Margin = new System.Windows.Forms.Padding(5);
            this.numCildren.Maximum = new decimal(new int[] {
            45,
            0,
            0,
            0});
            this.numCildren.Name = "numCildren";
            this.numCildren.Size = new System.Drawing.Size(44, 34);
            this.numCildren.TabIndex = 16;
            this.numCildren.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numCildren.ValueChanged += new System.EventHandler(this.numCildren_ValueChanged);
            // 
            // ucBirthday
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlBirthday);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F);
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "ucBirthday";
            this.Size = new System.Drawing.Size(370, 260);
            this.pnlBirthday.ResumeLayout(false);
            this.pnlBirthday.PerformLayout();
            this.grpPayBirthday.ResumeLayout(false);
            this.grpPayBirthday.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCildren)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBirthday;
        private System.Windows.Forms.GroupBox grpPayBirthday;
        private System.Windows.Forms.Button btnPayParkDark;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnPayPark;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.CheckBox ckbFoodInPlaygroung;
        private System.Windows.Forms.Label lblBillingData;
        private System.Windows.Forms.CheckBox ckbUsedScotch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox ckbDirtyOnTheGround;
        private System.Windows.Forms.NumericUpDown numCildren;
    }
}
