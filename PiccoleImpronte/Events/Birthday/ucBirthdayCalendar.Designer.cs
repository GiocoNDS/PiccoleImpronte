namespace PiccoleImpronte.Events.Birthday
{
    partial class ucBirthdayCalendar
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
            this.tabEvent = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.btnEventMultyPM = new System.Windows.Forms.Button();
            this.btnEventMultyAM = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnEventSilverPM = new System.Windows.Forms.Button();
            this.btnEventSilverAM = new System.Windows.Forms.Button();
            this.detBirthday = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnEventGoldPM = new System.Windows.Forms.Button();
            this.btnEventGoldAM = new System.Windows.Forms.Button();
            this.lblAssignedEntrances = new System.Windows.Forms.Label();
            this.tmrRefresh = new System.Windows.Forms.Timer(this.components);
            this.tabEvent.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabEvent
            // 
            this.tabEvent.ColumnCount = 2;
            this.tabEvent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabEvent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabEvent.Controls.Add(this.groupBox3, 0, 2);
            this.tabEvent.Controls.Add(this.groupBox2, 1, 1);
            this.tabEvent.Controls.Add(this.detBirthday, 0, 0);
            this.tabEvent.Controls.Add(this.groupBox1, 0, 1);
            this.tabEvent.Controls.Add(this.lblAssignedEntrances, 0, 3);
            this.tabEvent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabEvent.Location = new System.Drawing.Point(0, 0);
            this.tabEvent.Margin = new System.Windows.Forms.Padding(0);
            this.tabEvent.Name = "tabEvent";
            this.tabEvent.RowCount = 4;
            this.tabEvent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tabEvent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabEvent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabEvent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tabEvent.Size = new System.Drawing.Size(340, 380);
            this.tabEvent.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.tabEvent.SetColumnSpan(this.groupBox3, 2);
            this.groupBox3.Controls.Add(this.tableLayoutPanel3);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(3, 193);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(334, 144);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Più Sale";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.btnEventMultyPM, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.btnEventMultyAM, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 27);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(328, 114);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // btnEventMultyPM
            // 
            this.btnEventMultyPM.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEventMultyPM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEventMultyPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEventMultyPM.Location = new System.Drawing.Point(3, 60);
            this.btnEventMultyPM.Name = "btnEventMultyPM";
            this.btnEventMultyPM.Size = new System.Drawing.Size(322, 51);
            this.btnEventMultyPM.TabIndex = 1;
            this.btnEventMultyPM.UseVisualStyleBackColor = true;
            this.btnEventMultyPM.Click += new System.EventHandler(this.btnEventMultyPM_Click);
            // 
            // btnEventMultyAM
            // 
            this.btnEventMultyAM.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEventMultyAM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEventMultyAM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEventMultyAM.Location = new System.Drawing.Point(3, 3);
            this.btnEventMultyAM.Name = "btnEventMultyAM";
            this.btnEventMultyAM.Size = new System.Drawing.Size(322, 51);
            this.btnEventMultyAM.TabIndex = 0;
            this.btnEventMultyAM.UseVisualStyleBackColor = true;
            this.btnEventMultyAM.Click += new System.EventHandler(this.btnEventMultyAM_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel2);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(173, 43);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(164, 144);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Sala Argento";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.btnEventSilverPM, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.btnEventSilverAM, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 27);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(158, 114);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // btnEventSilverPM
            // 
            this.btnEventSilverPM.BackColor = System.Drawing.Color.Silver;
            this.btnEventSilverPM.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEventSilverPM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEventSilverPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEventSilverPM.Location = new System.Drawing.Point(3, 60);
            this.btnEventSilverPM.Name = "btnEventSilverPM";
            this.btnEventSilverPM.Size = new System.Drawing.Size(152, 51);
            this.btnEventSilverPM.TabIndex = 1;
            this.btnEventSilverPM.UseVisualStyleBackColor = false;
            this.btnEventSilverPM.Click += new System.EventHandler(this.btnEventSilverPM_Click);
            // 
            // btnEventSilverAM
            // 
            this.btnEventSilverAM.BackColor = System.Drawing.Color.Silver;
            this.btnEventSilverAM.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEventSilverAM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEventSilverAM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEventSilverAM.Location = new System.Drawing.Point(3, 3);
            this.btnEventSilverAM.Name = "btnEventSilverAM";
            this.btnEventSilverAM.Size = new System.Drawing.Size(152, 51);
            this.btnEventSilverAM.TabIndex = 0;
            this.btnEventSilverAM.UseVisualStyleBackColor = false;
            this.btnEventSilverAM.Click += new System.EventHandler(this.btnEventSilverAM_Click);
            // 
            // detBirthday
            // 
            this.tabEvent.SetColumnSpan(this.detBirthday, 2);
            this.detBirthday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detBirthday.Location = new System.Drawing.Point(3, 3);
            this.detBirthday.Name = "detBirthday";
            this.detBirthday.Size = new System.Drawing.Size(334, 31);
            this.detBirthday.TabIndex = 0;
            this.detBirthday.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 43);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(164, 144);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Sala Oro";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btnEventGoldPM, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnEventGoldAM, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 27);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(158, 114);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btnEventGoldPM
            // 
            this.btnEventGoldPM.BackColor = System.Drawing.Color.Gold;
            this.btnEventGoldPM.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEventGoldPM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEventGoldPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEventGoldPM.Location = new System.Drawing.Point(3, 60);
            this.btnEventGoldPM.Name = "btnEventGoldPM";
            this.btnEventGoldPM.Size = new System.Drawing.Size(152, 51);
            this.btnEventGoldPM.TabIndex = 1;
            this.btnEventGoldPM.UseVisualStyleBackColor = false;
            this.btnEventGoldPM.Click += new System.EventHandler(this.btnEventGoldPM_Click);
            // 
            // btnEventGoldAM
            // 
            this.btnEventGoldAM.BackColor = System.Drawing.Color.Gold;
            this.btnEventGoldAM.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEventGoldAM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEventGoldAM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEventGoldAM.Location = new System.Drawing.Point(3, 3);
            this.btnEventGoldAM.Name = "btnEventGoldAM";
            this.btnEventGoldAM.Size = new System.Drawing.Size(152, 51);
            this.btnEventGoldAM.TabIndex = 0;
            this.btnEventGoldAM.UseVisualStyleBackColor = false;
            this.btnEventGoldAM.Click += new System.EventHandler(this.btnEventGoldAM_Click);
            // 
            // lblAssignedEntrances
            // 
            this.lblAssignedEntrances.AutoSize = true;
            this.tabEvent.SetColumnSpan(this.lblAssignedEntrances, 2);
            this.lblAssignedEntrances.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAssignedEntrances.Location = new System.Drawing.Point(3, 340);
            this.lblAssignedEntrances.Name = "lblAssignedEntrances";
            this.lblAssignedEntrances.Size = new System.Drawing.Size(334, 40);
            this.lblAssignedEntrances.TabIndex = 4;
            this.lblAssignedEntrances.Text = "Posti disponibili";
            this.lblAssignedEntrances.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tmrRefresh
            // 
            this.tmrRefresh.Interval = 1000;
            this.tmrRefresh.Tick += new System.EventHandler(this.tmrRefresh_Tick);
            // 
            // ucBirthdayCalendar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabEvent);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "ucBirthdayCalendar";
            this.Size = new System.Drawing.Size(340, 380);
            this.Load += new System.EventHandler(this.ucEvent_Load);
            this.tabEvent.ResumeLayout(false);
            this.tabEvent.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tabEvent;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DateTimePicker detBirthday;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button btnEventMultyPM;
        private System.Windows.Forms.Button btnEventMultyAM;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btnEventSilverPM;
        private System.Windows.Forms.Button btnEventSilverAM;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btnEventGoldPM;
        private System.Windows.Forms.Button btnEventGoldAM;
        private System.Windows.Forms.Label lblAssignedEntrances;
        private System.Windows.Forms.Timer tmrRefresh;
    }
}
