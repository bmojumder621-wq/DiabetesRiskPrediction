namespace DiabetesRiskPrediction
{
    partial class RecordsForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblRecordsHeading = new System.Windows.Forms.Label();
            this.dgvRecords = new System.Windows.Forms.DataGridView();
            this.btnBackRecords = new System.Windows.Forms.Button();
            this.btnDeletePrediction = new System.Windows.Forms.Button();
            this.btnRead = new System.Windows.Forms.Button();
            this.pnlRecords = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).BeginInit();
            this.pnlRecords.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRecordsHeading
            // 
            this.lblRecordsHeading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsHeading.AutoSize = true;
            this.lblRecordsHeading.BackColor = System.Drawing.Color.White;
            this.lblRecordsHeading.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRecordsHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsHeading.ForeColor = System.Drawing.Color.Navy;
            this.lblRecordsHeading.Location = new System.Drawing.Point(284, 44);
            this.lblRecordsHeading.Name = "lblRecordsHeading";
            this.lblRecordsHeading.Size = new System.Drawing.Size(394, 40);
            this.lblRecordsHeading.TabIndex = 0;
            this.lblRecordsHeading.Text = "PREDICTION HISTORY";
            // 
            // dgvRecords
            // 
            this.dgvRecords.AllowUserToAddRows = false;
            this.dgvRecords.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecords.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRecords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecords.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRecords.EnableHeadersVisualStyles = false;
            this.dgvRecords.GridColor = System.Drawing.Color.LightGray;
            this.dgvRecords.Location = new System.Drawing.Point(31, 108);
            this.dgvRecords.Name = "dgvRecords";
            this.dgvRecords.ReadOnly = true;
            this.dgvRecords.RowHeadersWidth = 51;
            this.dgvRecords.RowTemplate.Height = 24;
            this.dgvRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecords.Size = new System.Drawing.Size(923, 360);
            this.dgvRecords.TabIndex = 1;
            // 
            // btnBackRecords
            // 
            this.btnBackRecords.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnBackRecords.BackColor = System.Drawing.Color.DimGray;
            this.btnBackRecords.FlatAppearance.BorderSize = 0;
            this.btnBackRecords.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackRecords.ForeColor = System.Drawing.Color.White;
            this.btnBackRecords.Location = new System.Drawing.Point(395, 487);
            this.btnBackRecords.Name = "btnBackRecords";
            this.btnBackRecords.Size = new System.Drawing.Size(208, 33);
            this.btnBackRecords.TabIndex = 2;
            this.btnBackRecords.Text = "Back to Dashboard";
            this.btnBackRecords.UseVisualStyleBackColor = false;
            this.btnBackRecords.Click += new System.EventHandler(this.btnBackRecords_Click);
            // 
            // btnDeletePrediction
            // 
            this.btnDeletePrediction.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDeletePrediction.BackColor = System.Drawing.Color.Crimson;
            this.btnDeletePrediction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePrediction.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeletePrediction.ForeColor = System.Drawing.Color.White;
            this.btnDeletePrediction.Location = new System.Drawing.Point(620, 487);
            this.btnDeletePrediction.Name = "btnDeletePrediction";
            this.btnDeletePrediction.Size = new System.Drawing.Size(145, 33);
            this.btnDeletePrediction.TabIndex = 3;
            this.btnDeletePrediction.Text = "Delete";
            this.btnDeletePrediction.UseVisualStyleBackColor = false;
            this.btnDeletePrediction.Click += new System.EventHandler(this.btnDeletePrediction_Click);
            // 
            // btnRead
            // 
            this.btnRead.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRead.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRead.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRead.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRead.ForeColor = System.Drawing.Color.White;
            this.btnRead.Location = new System.Drawing.Point(231, 487);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(149, 33);
            this.btnRead.TabIndex = 4;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = false;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // pnlRecords
            // 
            this.pnlRecords.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRecords.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlRecords.Controls.Add(this.btnRead);
            this.pnlRecords.Controls.Add(this.btnDeletePrediction);
            this.pnlRecords.Controls.Add(this.btnBackRecords);
            this.pnlRecords.Controls.Add(this.dgvRecords);
            this.pnlRecords.Controls.Add(this.lblRecordsHeading);
            this.pnlRecords.Location = new System.Drawing.Point(0, 0);
            this.pnlRecords.Name = "pnlRecords";
            this.pnlRecords.Size = new System.Drawing.Size(982, 553);
            this.pnlRecords.TabIndex = 5;
            // 
            // RecordsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(982, 553);
            this.Controls.Add(this.pnlRecords);
            this.Name = "RecordsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Prediction Records";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).EndInit();
            this.pnlRecords.ResumeLayout(false);
            this.pnlRecords.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblRecordsHeading;
        private System.Windows.Forms.DataGridView dgvRecords;
        private System.Windows.Forms.Button btnBackRecords;
        private System.Windows.Forms.Button btnDeletePrediction;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Panel pnlRecords;
    }
}