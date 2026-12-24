namespace DiabetesRiskPrediction
{
    partial class PatientDetailsForm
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
            this.lblDetailsHeading = new System.Windows.Forms.Label();
            this.dgvPatientDetails = new System.Windows.Forms.DataGridView();
            this.btnBackDetails = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRead = new System.Windows.Forms.Button();
            this.pnlPatientDetails = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientDetails)).BeginInit();
            this.pnlPatientDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDetailsHeading
            // 
            this.lblDetailsHeading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblDetailsHeading.AutoSize = true;
            this.lblDetailsHeading.BackColor = System.Drawing.Color.White;
            this.lblDetailsHeading.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDetailsHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailsHeading.ForeColor = System.Drawing.Color.Navy;
            this.lblDetailsHeading.Location = new System.Drawing.Point(316, 42);
            this.lblDetailsHeading.Name = "lblDetailsHeading";
            this.lblDetailsHeading.Size = new System.Drawing.Size(317, 40);
            this.lblDetailsHeading.TabIndex = 0;
            this.lblDetailsHeading.Text = "PATIENT DETAILS";
            // 
            // dgvPatientDetails
            // 
            this.dgvPatientDetails.AllowUserToAddRows = false;
            this.dgvPatientDetails.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvPatientDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPatientDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPatientDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPatientDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPatientDetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPatientDetails.EnableHeadersVisualStyles = false;
            this.dgvPatientDetails.GridColor = System.Drawing.Color.LightGray;
            this.dgvPatientDetails.Location = new System.Drawing.Point(35, 103);
            this.dgvPatientDetails.Name = "dgvPatientDetails";
            this.dgvPatientDetails.RowHeadersWidth = 51;
            this.dgvPatientDetails.RowTemplate.Height = 24;
            this.dgvPatientDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatientDetails.Size = new System.Drawing.Size(909, 367);
            this.dgvPatientDetails.TabIndex = 1;
            // 
            // btnBackDetails
            // 
            this.btnBackDetails.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnBackDetails.BackColor = System.Drawing.Color.DimGray;
            this.btnBackDetails.FlatAppearance.BorderSize = 0;
            this.btnBackDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackDetails.ForeColor = System.Drawing.Color.White;
            this.btnBackDetails.Location = new System.Drawing.Point(388, 489);
            this.btnBackDetails.Name = "btnBackDetails";
            this.btnBackDetails.Size = new System.Drawing.Size(221, 34);
            this.btnBackDetails.TabIndex = 2;
            this.btnBackDetails.Text = "Back to Dashboard";
            this.btnBackDetails.UseVisualStyleBackColor = false;
            this.btnBackDetails.Click += new System.EventHandler(this.btnBackDetails_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDelete.BackColor = System.Drawing.Color.Crimson;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(632, 489);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(135, 34);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRead
            // 
            this.btnRead.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRead.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRead.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRead.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRead.ForeColor = System.Drawing.Color.White;
            this.btnRead.Location = new System.Drawing.Point(248, 489);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(122, 34);
            this.btnRead.TabIndex = 4;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = false;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // pnlPatientDetails
            // 
            this.pnlPatientDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPatientDetails.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlPatientDetails.Controls.Add(this.btnRead);
            this.pnlPatientDetails.Controls.Add(this.btnDelete);
            this.pnlPatientDetails.Controls.Add(this.btnBackDetails);
            this.pnlPatientDetails.Controls.Add(this.dgvPatientDetails);
            this.pnlPatientDetails.Controls.Add(this.lblDetailsHeading);
            this.pnlPatientDetails.Location = new System.Drawing.Point(0, 0);
            this.pnlPatientDetails.Name = "pnlPatientDetails";
            this.pnlPatientDetails.Size = new System.Drawing.Size(982, 553);
            this.pnlPatientDetails.TabIndex = 5;
            // 
            // PatientDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(982, 553);
            this.Controls.Add(this.pnlPatientDetails);
            this.Name = "PatientDetailsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Patient Details";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientDetails)).EndInit();
            this.pnlPatientDetails.ResumeLayout(false);
            this.pnlPatientDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblDetailsHeading;
        private System.Windows.Forms.DataGridView dgvPatientDetails;
        private System.Windows.Forms.Button btnBackDetails;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Panel pnlPatientDetails;
    }
}