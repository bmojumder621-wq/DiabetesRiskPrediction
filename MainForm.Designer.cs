namespace DiabetesRiskPrediction
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.lblHeading = new System.Windows.Forms.Label();
            this.btnPatient = new System.Windows.Forms.Button();
            this.btnPrediction = new System.Windows.Forms.Button();
            this.btnRecords = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnPatientDetails = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnHelp = new System.Windows.Forms.Button();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlMainimage = new System.Windows.Forms.Panel();
            this.picDimage = new System.Windows.Forms.PictureBox();
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.pnlDashboardtitle = new System.Windows.Forms.Panel();
            this.pnlMain.SuspendLayout();
            this.pnlMainimage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDimage)).BeginInit();
            this.pnlDashboard.SuspendLayout();
            this.pnlDashboardtitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            this.lblHeading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.Location = new System.Drawing.Point(35, 26);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(879, 38);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "DIABETES RISK PREDICTION SYSTEM DASHBOARD";
            // 
            // btnPatient
            // 
            this.btnPatient.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPatient.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPatient.ForeColor = System.Drawing.Color.White;
            this.btnPatient.Location = new System.Drawing.Point(73, 8);
            this.btnPatient.Name = "btnPatient";
            this.btnPatient.Size = new System.Drawing.Size(373, 35);
            this.btnPatient.TabIndex = 1;
            this.btnPatient.Text = "Patient Management";
            this.btnPatient.UseVisualStyleBackColor = false;
            this.btnPatient.Click += new System.EventHandler(this.btnPatient_Click);
            // 
            // btnPrediction
            // 
            this.btnPrediction.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPrediction.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnPrediction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrediction.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrediction.ForeColor = System.Drawing.Color.White;
            this.btnPrediction.Location = new System.Drawing.Point(73, 115);
            this.btnPrediction.Name = "btnPrediction";
            this.btnPrediction.Size = new System.Drawing.Size(373, 35);
            this.btnPrediction.TabIndex = 2;
            this.btnPrediction.Text = "Risk Prediction";
            this.btnPrediction.UseVisualStyleBackColor = false;
            this.btnPrediction.Click += new System.EventHandler(this.btnPrediction_Click);
            // 
            // btnRecords
            // 
            this.btnRecords.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRecords.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRecords.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecords.ForeColor = System.Drawing.Color.White;
            this.btnRecords.Location = new System.Drawing.Point(73, 223);
            this.btnRecords.Name = "btnRecords";
            this.btnRecords.Size = new System.Drawing.Size(373, 35);
            this.btnRecords.TabIndex = 3;
            this.btnRecords.Text = "View Records";
            this.btnRecords.UseVisualStyleBackColor = false;
            this.btnRecords.Click += new System.EventHandler(this.btnRecords_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLogout.BackColor = System.Drawing.Color.Crimson;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(139, 422);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(233, 38);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnPatientDetails
            // 
            this.btnPatientDetails.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPatientDetails.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnPatientDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatientDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPatientDetails.ForeColor = System.Drawing.Color.White;
            this.btnPatientDetails.Location = new System.Drawing.Point(73, 62);
            this.btnPatientDetails.Name = "btnPatientDetails";
            this.btnPatientDetails.Size = new System.Drawing.Size(373, 35);
            this.btnPatientDetails.TabIndex = 5;
            this.btnPatientDetails.Text = "Patient Details";
            this.btnPatientDetails.UseVisualStyleBackColor = false;
            this.btnPatientDetails.Click += new System.EventHandler(this.btnPatientDetails_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnUpdate.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(73, 170);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(373, 35);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "Update Patient";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnReport
            // 
            this.btnReport.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnReport.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReport.ForeColor = System.Drawing.Color.White;
            this.btnReport.Location = new System.Drawing.Point(73, 275);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(373, 35);
            this.btnReport.TabIndex = 7;
            this.btnReport.Text = "View Reports";
            this.btnReport.UseVisualStyleBackColor = false;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // btnHelp
            // 
            this.btnHelp.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnHelp.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHelp.ForeColor = System.Drawing.Color.White;
            this.btnHelp.Location = new System.Drawing.Point(73, 377);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(373, 35);
            this.btnHelp.TabIndex = 8;
            this.btnHelp.Text = "Help And User Guide";
            this.btnHelp.UseVisualStyleBackColor = false;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnChangePassword.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(73, 327);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(373, 35);
            this.btnChangePassword.TabIndex = 9;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlMain.Controls.Add(this.pnlMainimage);
            this.pnlMain.Controls.Add(this.pnlDashboard);
            this.pnlMain.Controls.Add(this.pnlDashboardtitle);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(982, 553);
            this.pnlMain.TabIndex = 10;
            // 
            // pnlMainimage
            // 
            this.pnlMainimage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMainimage.BackColor = System.Drawing.Color.White;
            this.pnlMainimage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMainimage.Controls.Add(this.picDimage);
            this.pnlMainimage.Location = new System.Drawing.Point(518, 81);
            this.pnlMainimage.Name = "pnlMainimage";
            this.pnlMainimage.Size = new System.Drawing.Size(464, 472);
            this.pnlMainimage.TabIndex = 12;
            // 
            // picDimage
            // 
            this.picDimage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.picDimage.Image = ((System.Drawing.Image)(resources.GetObject("picDimage.Image")));
            this.picDimage.Location = new System.Drawing.Point(105, 108);
            this.picDimage.Name = "picDimage";
            this.picDimage.Size = new System.Drawing.Size(252, 253);
            this.picDimage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDimage.TabIndex = 0;
            this.picDimage.TabStop = false;
            // 
            // pnlDashboard
            // 
            this.pnlDashboard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlDashboard.BackColor = System.Drawing.Color.White;
            this.pnlDashboard.Controls.Add(this.btnRecords);
            this.pnlDashboard.Controls.Add(this.btnPatient);
            this.pnlDashboard.Controls.Add(this.btnLogout);
            this.pnlDashboard.Controls.Add(this.btnHelp);
            this.pnlDashboard.Controls.Add(this.btnChangePassword);
            this.pnlDashboard.Controls.Add(this.btnPatientDetails);
            this.pnlDashboard.Controls.Add(this.btnPrediction);
            this.pnlDashboard.Controls.Add(this.btnReport);
            this.pnlDashboard.Controls.Add(this.btnUpdate);
            this.pnlDashboard.Location = new System.Drawing.Point(0, 81);
            this.pnlDashboard.Name = "pnlDashboard";
            this.pnlDashboard.Size = new System.Drawing.Size(519, 471);
            this.pnlDashboard.TabIndex = 10;
            // 
            // pnlDashboardtitle
            // 
            this.pnlDashboardtitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDashboardtitle.BackColor = System.Drawing.Color.Navy;
            this.pnlDashboardtitle.Controls.Add(this.lblHeading);
            this.pnlDashboardtitle.ForeColor = System.Drawing.Color.White;
            this.pnlDashboardtitle.Location = new System.Drawing.Point(0, 0);
            this.pnlDashboardtitle.Name = "pnlDashboardtitle";
            this.pnlDashboardtitle.Size = new System.Drawing.Size(982, 83);
            this.pnlDashboardtitle.TabIndex = 11;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(982, 553);
            this.Controls.Add(this.pnlMain);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Diabetes Risk Prediction - Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlMain.ResumeLayout(false);
            this.pnlMainimage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picDimage)).EndInit();
            this.pnlDashboard.ResumeLayout(false);
            this.pnlDashboardtitle.ResumeLayout(false);
            this.pnlDashboardtitle.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Button btnPatient;
        private System.Windows.Forms.Button btnPrediction;
        private System.Windows.Forms.Button btnRecords;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnPatientDetails;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlDashboardtitle;
        private System.Windows.Forms.Panel pnlMainimage;
        private System.Windows.Forms.PictureBox picDimage;
    }
}