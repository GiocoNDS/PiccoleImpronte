namespace PiccoleImpronte.Forms
{
    partial class FrmBirthday
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmBirthday));
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.btnPayPark = new System.Windows.Forms.Button();
            this.lblBillingData = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.numCildren = new System.Windows.Forms.NumericUpDown();
            this.ckbDirtyOnTheGround = new System.Windows.Forms.CheckBox();
            this.ckbUsedScotch = new System.Windows.Forms.CheckBox();
            this.ckbFoodInPlaygroung = new System.Windows.Forms.CheckBox();
            this.grpPayBirthday = new System.Windows.Forms.GroupBox();
            this.btnPayParkDark = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCildren)).BeginInit();
            this.grpPayBirthday.SuspendLayout();
            this.SuspendLayout();
            // 
            // numAmount
            // 
            this.numAmount.DecimalPlaces = 2;
            this.numAmount.Location = new System.Drawing.Point(10, 29);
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
            // btnPayPark
            // 
            this.btnPayPark.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayPark.Location = new System.Drawing.Point(10, 69);
            this.btnPayPark.Margin = new System.Windows.Forms.Padding(7);
            this.btnPayPark.Name = "btnPayPark";
            this.btnPayPark.Size = new System.Drawing.Size(121, 28);
            this.btnPayPark.TabIndex = 6;
            this.btnPayPark.Text = "Aggiungi";
            this.btnPayPark.UseVisualStyleBackColor = true;
            this.btnPayPark.Click += new System.EventHandler(this.btnPayPark_Click);
            // 
            // lblBillingData
            // 
            this.lblBillingData.AutoSize = true;
            this.lblBillingData.Location = new System.Drawing.Point(29, 9);
            this.lblBillingData.Name = "lblBillingData";
            this.lblBillingData.Size = new System.Drawing.Size(322, 116);
            this.lblBillingData.TabIndex = 14;
            this.lblBillingData.Text = "Compliano a nome di {0} {1} \r\nNumero di telefono: {2}\r\n\r\nExtra: {3}-{4}";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(97, 210);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 29);
            this.label1.TabIndex = 15;
            this.label1.Text = "n° Bambini";
            // 
            // numCildren
            // 
            this.numCildren.Location = new System.Drawing.Point(33, 208);
            this.numCildren.Maximum = new decimal(new int[] {
            45,
            0,
            0,
            0});
            this.numCildren.Name = "numCildren";
            this.numCildren.Size = new System.Drawing.Size(58, 34);
            this.numCildren.TabIndex = 16;
            this.numCildren.ValueChanged += new System.EventHandler(this.numCildren_ValueChanged);
            // 
            // ckbDirtyOnTheGround
            // 
            this.ckbDirtyOnTheGround.AutoSize = true;
            this.ckbDirtyOnTheGround.Location = new System.Drawing.Point(12, 108);
            this.ckbDirtyOnTheGround.Name = "ckbDirtyOnTheGround";
            this.ckbDirtyOnTheGround.Size = new System.Drawing.Size(220, 33);
            this.ckbDirtyOnTheGround.TabIndex = 17;
            this.ckbDirtyOnTheGround.Text = "Sporco per Terra";
            this.ckbDirtyOnTheGround.UseVisualStyleBackColor = true;
            this.ckbDirtyOnTheGround.CheckedChanged += new System.EventHandler(this.ckbDirtyOnTheGround_CheckedChanged);
            // 
            // ckbUsedScotch
            // 
            this.ckbUsedScotch.AutoSize = true;
            this.ckbUsedScotch.Location = new System.Drawing.Point(12, 142);
            this.ckbUsedScotch.Name = "ckbUsedScotch";
            this.ckbUsedScotch.Size = new System.Drawing.Size(217, 33);
            this.ckbUsedScotch.TabIndex = 18;
            this.ckbUsedScotch.Text = "Uso dello Scotch";
            this.ckbUsedScotch.UseVisualStyleBackColor = true;
            this.ckbUsedScotch.CheckedChanged += new System.EventHandler(this.ckBUsedScotch_CheckedChanged);
            // 
            // ckbFoodInPlaygroung
            // 
            this.ckbFoodInPlaygroung.AutoSize = true;
            this.ckbFoodInPlaygroung.Location = new System.Drawing.Point(12, 176);
            this.ckbFoodInPlaygroung.Name = "ckbFoodInPlaygroung";
            this.ckbFoodInPlaygroung.Size = new System.Drawing.Size(194, 33);
            this.ckbFoodInPlaygroung.TabIndex = 19;
            this.ckbFoodInPlaygroung.Text = "Cibo nel Parco";
            this.ckbFoodInPlaygroung.UseVisualStyleBackColor = true;
            this.ckbFoodInPlaygroung.CheckedChanged += new System.EventHandler(this.ckbFoodInPlaygroung_CheckedChanged);
            // 
            // grpPayBirthday
            // 
            this.grpPayBirthday.Controls.Add(this.btnPayParkDark);
            this.grpPayBirthday.Controls.Add(this.label2);
            this.grpPayBirthday.Controls.Add(this.btnPayPark);
            this.grpPayBirthday.Controls.Add(this.numAmount);
            this.grpPayBirthday.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPayBirthday.Location = new System.Drawing.Point(240, 101);
            this.grpPayBirthday.Name = "grpPayBirthday";
            this.grpPayBirthday.Size = new System.Drawing.Size(135, 137);
            this.grpPayBirthday.TabIndex = 20;
            this.grpPayBirthday.TabStop = false;
            this.grpPayBirthday.Text = "Importo";
            // 
            // btnPayParkDark
            // 
            this.btnPayParkDark.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayParkDark.Location = new System.Drawing.Point(10, 105);
            this.btnPayParkDark.Margin = new System.Windows.Forms.Padding(7);
            this.btnPayParkDark.Name = "btnPayParkDark";
            this.btnPayParkDark.Size = new System.Drawing.Size(121, 28);
            this.btnPayParkDark.TabIndex = 9;
            this.btnPayParkDark.Text = "Silvia";
            this.btnPayParkDark.UseVisualStyleBackColor = true;
            this.btnPayParkDark.Click += new System.EventHandler(this.btnPayParkDark_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(101, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 29);
            this.label2.TabIndex = 8;
            this.label2.Text = "€";
            // 
            // FrmBirthday
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(387, 248);
            this.Controls.Add(this.grpPayBirthday);
            this.Controls.Add(this.ckbFoodInPlaygroung);
            this.Controls.Add(this.ckbUsedScotch);
            this.Controls.Add(this.ckbDirtyOnTheGround);
            this.Controls.Add(this.numCildren);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblBillingData);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "FrmBirthday";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Compleanno del";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmBirthday_FormClosed);
            this.Load += new System.EventHandler(this.FrmBirthday_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCildren)).EndInit();
            this.grpPayBirthday.ResumeLayout(false);
            this.grpPayBirthday.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.Button btnPayPark;
        private System.Windows.Forms.Label lblBillingData;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numCildren;
        private System.Windows.Forms.CheckBox ckbDirtyOnTheGround;
        private System.Windows.Forms.CheckBox ckbUsedScotch;
        private System.Windows.Forms.CheckBox ckbFoodInPlaygroung;
        private System.Windows.Forms.GroupBox grpPayBirthday;
        private System.Windows.Forms.Button btnPayParkDark;
        private System.Windows.Forms.Label label2;
    }
}