namespace DiabetesRiskPrediction
{
    partial class HelpForm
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
            this.lblHelpHeading = new System.Windows.Forms.Label();
            this.lblLoginHelp = new System.Windows.Forms.Label();
            this.lblPatientHelp = new System.Windows.Forms.Label();
            this.lblPredictionHelp = new System.Windows.Forms.Label();
            this.lblRecordsHelp = new System.Windows.Forms.Label();
            this.lblUpdateHelp = new System.Windows.Forms.Label();
            this.btnBackHelp = new System.Windows.Forms.Button();
            this.pnlHelp = new System.Windows.Forms.Panel();
            this.pnlHelp.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHelpHeading
            // 
            this.lblHelpHeading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblHelpHeading.AutoSize = true;
            this.lblHelpHeading.BackColor = System.Drawing.Color.White;
            this.lblHelpHeading.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblHelpHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHelpHeading.ForeColor = System.Drawing.Color.Navy;
            this.lblHelpHeading.Location = new System.Drawing.Point(288, 64);
            this.lblHelpHeading.Name = "lblHelpHeading";
            this.lblHelpHeading.Size = new System.Drawing.Size(417, 40);
            this.lblHelpHeading.TabIndex = 0;
            this.lblHelpHeading.Text = "HELP AND USER GIUDE";
            // 
            // lblLoginHelp
            // 
            this.lblLoginHelp.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblLoginHelp.AutoSize = true;
            this.lblLoginHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoginHelp.Location = new System.Drawing.Point(213, 151);
            this.lblLoginHelp.Name = "lblLoginHelp";
            this.lblLoginHelp.Size = new System.Drawing.Size(592, 25);
            this.lblLoginHelp.TabIndex = 1;
            this.lblLoginHelp.Text = "1. Login: Enter your username and password to access the system.";
            // 
            // lblPatientHelp
            // 
            this.lblPatientHelp.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPatientHelp.AutoSize = true;
            this.lblPatientHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientHelp.Location = new System.Drawing.Point(213, 226);
            this.lblPatientHelp.Name = "lblPatientHelp";
            this.lblPatientHelp.Size = new System.Drawing.Size(556, 25);
            this.lblPatientHelp.TabIndex = 2;
            this.lblPatientHelp.Text = "2. Add Patient: Enter patient information and click Save Patient.";
            // 
            // lblPredictionHelp
            // 
            this.lblPredictionHelp.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPredictionHelp.AutoSize = true;
            this.lblPredictionHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPredictionHelp.Location = new System.Drawing.Point(213, 292);
            this.lblPredictionHelp.Name = "lblPredictionHelp";
            this.lblPredictionHelp.Size = new System.Drawing.Size(569, 25);
            this.lblPredictionHelp.TabIndex = 3;
            this.lblPredictionHelp.Text = "3. Risk Prediction: Enter health information and click Predict Risk.";
            // 
            // lblRecordsHelp
            // 
            this.lblRecordsHelp.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsHelp.AutoSize = true;
            this.lblRecordsHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsHelp.Location = new System.Drawing.Point(213, 354);
            this.lblRecordsHelp.Name = "lblRecordsHelp";
            this.lblRecordsHelp.Size = new System.Drawing.Size(633, 25);
            this.lblRecordsHelp.TabIndex = 4;
            this.lblRecordsHelp.Text = "4. View Records: Click View Records to see previous prediction records.";
            // 
            // lblUpdateHelp
            // 
            this.lblUpdateHelp.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblUpdateHelp.AutoSize = true;
            this.lblUpdateHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdateHelp.Location = new System.Drawing.Point(213, 425);
            this.lblUpdateHelp.Name = "lblUpdateHelp";
            this.lblUpdateHelp.Size = new System.Drawing.Size(647, 25);
            this.lblUpdateHelp.TabIndex = 5;
            this.lblUpdateHelp.Text = "5. Update Patient: Search using Patient ID and update patient information.";
            // 
            // btnBackHelp
            // 
            this.btnBackHelp.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnBackHelp.BackColor = System.Drawing.Color.DimGray;
            this.btnBackHelp.FlatAppearance.BorderSize = 0;
            this.btnBackHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackHelp.ForeColor = System.Drawing.Color.White;
            this.btnBackHelp.Location = new System.Drawing.Point(395, 466);
            this.btnBackHelp.Name = "btnBackHelp";
            this.btnBackHelp.Size = new System.Drawing.Size(242, 36);
            this.btnBackHelp.TabIndex = 6;
            this.btnBackHelp.Text = "Back to Dashboard";
            this.btnBackHelp.UseVisualStyleBackColor = false;
            this.btnBackHelp.Click += new System.EventHandler(this.btnBackHelp_Click);
            // 
            // pnlHelp
            // 
            this.pnlHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHelp.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlHelp.Controls.Add(this.btnBackHelp);
            this.pnlHelp.Controls.Add(this.lblUpdateHelp);
            this.pnlHelp.Controls.Add(this.lblRecordsHelp);
            this.pnlHelp.Controls.Add(this.lblPredictionHelp);
            this.pnlHelp.Controls.Add(this.lblPatientHelp);
            this.pnlHelp.Controls.Add(this.lblLoginHelp);
            this.pnlHelp.Controls.Add(this.lblHelpHeading);
            this.pnlHelp.Location = new System.Drawing.Point(0, 0);
            this.pnlHelp.Name = "pnlHelp";
            this.pnlHelp.Size = new System.Drawing.Size(982, 553);
            this.pnlHelp.TabIndex = 7;
            // 
            // HelpForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(982, 553);
            this.Controls.Add(this.pnlHelp);
            this.Name = "HelpForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Help & User Guide";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlHelp.ResumeLayout(false);
            this.pnlHelp.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblHelpHeading;
        private System.Windows.Forms.Label lblLoginHelp;
        private System.Windows.Forms.Label lblPatientHelp;
        private System.Windows.Forms.Label lblPredictionHelp;
        private System.Windows.Forms.Label lblRecordsHelp;
        private System.Windows.Forms.Label lblUpdateHelp;
        private System.Windows.Forms.Button btnBackHelp;
        private System.Windows.Forms.Panel pnlHelp;
    }
}