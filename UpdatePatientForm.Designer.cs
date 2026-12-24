namespace DiabetesRiskPrediction
{
    partial class UpdatePatientForm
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
            this.lblUpdateHeading = new System.Windows.Forms.Label();
            this.lblPatientID = new System.Windows.Forms.Label();
            this.txtSearchPatientID = new System.Windows.Forms.TextBox();
            this.btnSearchPatient = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtUpdateName = new System.Windows.Forms.TextBox();
            this.txtUpdateAge = new System.Windows.Forms.TextBox();
            this.txtUpdateBMI = new System.Windows.Forms.TextBox();
            this.txtUpdateGlucose = new System.Windows.Forms.TextBox();
            this.txtUpdateBloodPressure = new System.Windows.Forms.TextBox();
            this.btnUpdatePatient = new System.Windows.Forms.Button();
            this.btnBackUpdate = new System.Windows.Forms.Button();
            this.pnlUpdatePatient = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdoUpdateFemale = new System.Windows.Forms.RadioButton();
            this.rdoUpdateMale = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdoUpdateFamilyNo = new System.Windows.Forms.RadioButton();
            this.rdoUpdateFamilyYes = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.rdoUpdateActiveNo = new System.Windows.Forms.RadioButton();
            this.rdoUpdateActiveYes = new System.Windows.Forms.RadioButton();
            this.pnlUpdatePatient.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblUpdateHeading
            // 
            this.lblUpdateHeading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblUpdateHeading.AutoSize = true;
            this.lblUpdateHeading.BackColor = System.Drawing.Color.White;
            this.lblUpdateHeading.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblUpdateHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdateHeading.ForeColor = System.Drawing.Color.Navy;
            this.lblUpdateHeading.Location = new System.Drawing.Point(217, 50);
            this.lblUpdateHeading.Name = "lblUpdateHeading";
            this.lblUpdateHeading.Size = new System.Drawing.Size(564, 40);
            this.lblUpdateHeading.TabIndex = 0;
            this.lblUpdateHeading.Text = "UPDATE PATIENT INFORMATION";
            // 
            // lblPatientID
            // 
            this.lblPatientID.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPatientID.AutoSize = true;
            this.lblPatientID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientID.Location = new System.Drawing.Point(343, 112);
            this.lblPatientID.Name = "lblPatientID";
            this.lblPatientID.Size = new System.Drawing.Size(133, 20);
            this.lblPatientID.TabIndex = 1;
            this.lblPatientID.Text = "Enter Patient ID:";
            // 
            // txtSearchPatientID
            // 
            this.txtSearchPatientID.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtSearchPatientID.Location = new System.Drawing.Point(482, 110);
            this.txtSearchPatientID.Name = "txtSearchPatientID";
            this.txtSearchPatientID.Size = new System.Drawing.Size(190, 22);
            this.txtSearchPatientID.TabIndex = 2;
            // 
            // btnSearchPatient
            // 
            this.btnSearchPatient.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSearchPatient.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSearchPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchPatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchPatient.ForeColor = System.Drawing.Color.White;
            this.btnSearchPatient.Location = new System.Drawing.Point(482, 151);
            this.btnSearchPatient.Name = "btnSearchPatient";
            this.btnSearchPatient.Size = new System.Drawing.Size(126, 31);
            this.btnSearchPatient.TabIndex = 3;
            this.btnSearchPatient.Text = "Search";
            this.btnSearchPatient.UseVisualStyleBackColor = false;
            this.btnSearchPatient.Click += new System.EventHandler(this.btnSearchPatient_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(241, 201);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Patient Name:";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(297, 236);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Age:";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(277, 275);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Gender:";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(299, 307);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(33, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "BMI:";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(272, 345);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "Glucose:";
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(229, 382);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 16);
            this.label6.TabIndex = 9;
            this.label6.Text = "Blood Pressure:";
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(237, 419);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(95, 16);
            this.label7.TabIndex = 10;
            this.label7.Text = "Family History:";
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(221, 462);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(111, 16);
            this.label8.TabIndex = 11;
            this.label8.Text = "Physically Active:";
            // 
            // txtUpdateName
            // 
            this.txtUpdateName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtUpdateName.Location = new System.Drawing.Point(338, 198);
            this.txtUpdateName.Name = "txtUpdateName";
            this.txtUpdateName.Size = new System.Drawing.Size(188, 22);
            this.txtUpdateName.TabIndex = 12;
            // 
            // txtUpdateAge
            // 
            this.txtUpdateAge.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtUpdateAge.Location = new System.Drawing.Point(338, 233);
            this.txtUpdateAge.Name = "txtUpdateAge";
            this.txtUpdateAge.Size = new System.Drawing.Size(188, 22);
            this.txtUpdateAge.TabIndex = 13;
            // 
            // txtUpdateBMI
            // 
            this.txtUpdateBMI.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtUpdateBMI.Location = new System.Drawing.Point(338, 304);
            this.txtUpdateBMI.Name = "txtUpdateBMI";
            this.txtUpdateBMI.Size = new System.Drawing.Size(188, 22);
            this.txtUpdateBMI.TabIndex = 15;
            // 
            // txtUpdateGlucose
            // 
            this.txtUpdateGlucose.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtUpdateGlucose.Location = new System.Drawing.Point(338, 342);
            this.txtUpdateGlucose.Name = "txtUpdateGlucose";
            this.txtUpdateGlucose.Size = new System.Drawing.Size(188, 22);
            this.txtUpdateGlucose.TabIndex = 16;
            // 
            // txtUpdateBloodPressure
            // 
            this.txtUpdateBloodPressure.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtUpdateBloodPressure.Location = new System.Drawing.Point(338, 379);
            this.txtUpdateBloodPressure.Name = "txtUpdateBloodPressure";
            this.txtUpdateBloodPressure.Size = new System.Drawing.Size(188, 22);
            this.txtUpdateBloodPressure.TabIndex = 17;
            // 
            // btnUpdatePatient
            // 
            this.btnUpdatePatient.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnUpdatePatient.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnUpdatePatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdatePatient.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePatient.Location = new System.Drawing.Point(365, 491);
            this.btnUpdatePatient.Name = "btnUpdatePatient";
            this.btnUpdatePatient.Size = new System.Drawing.Size(127, 37);
            this.btnUpdatePatient.TabIndex = 20;
            this.btnUpdatePatient.Text = "Update";
            this.btnUpdatePatient.UseVisualStyleBackColor = false;
            this.btnUpdatePatient.Click += new System.EventHandler(this.btnUpdatePatient_Click);
            // 
            // btnBackUpdate
            // 
            this.btnBackUpdate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnBackUpdate.BackColor = System.Drawing.Color.DimGray;
            this.btnBackUpdate.FlatAppearance.BorderSize = 0;
            this.btnBackUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackUpdate.ForeColor = System.Drawing.Color.White;
            this.btnBackUpdate.Location = new System.Drawing.Point(582, 307);
            this.btnBackUpdate.Name = "btnBackUpdate";
            this.btnBackUpdate.Size = new System.Drawing.Size(199, 37);
            this.btnBackUpdate.TabIndex = 21;
            this.btnBackUpdate.Text = "Back to Dashboard";
            this.btnBackUpdate.UseVisualStyleBackColor = false;
            this.btnBackUpdate.Click += new System.EventHandler(this.btnBackUpdate_Click);
            // 
            // pnlUpdatePatient
            // 
            this.pnlUpdatePatient.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlUpdatePatient.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlUpdatePatient.Controls.Add(this.btnBackUpdate);
            this.pnlUpdatePatient.Controls.Add(this.btnUpdatePatient);
            this.pnlUpdatePatient.Controls.Add(this.txtUpdateBloodPressure);
            this.pnlUpdatePatient.Controls.Add(this.txtUpdateGlucose);
            this.pnlUpdatePatient.Controls.Add(this.txtUpdateBMI);
            this.pnlUpdatePatient.Controls.Add(this.txtUpdateAge);
            this.pnlUpdatePatient.Controls.Add(this.txtUpdateName);
            this.pnlUpdatePatient.Controls.Add(this.label8);
            this.pnlUpdatePatient.Controls.Add(this.label7);
            this.pnlUpdatePatient.Controls.Add(this.label6);
            this.pnlUpdatePatient.Controls.Add(this.label5);
            this.pnlUpdatePatient.Controls.Add(this.label4);
            this.pnlUpdatePatient.Controls.Add(this.label3);
            this.pnlUpdatePatient.Controls.Add(this.label2);
            this.pnlUpdatePatient.Controls.Add(this.label1);
            this.pnlUpdatePatient.Controls.Add(this.btnSearchPatient);
            this.pnlUpdatePatient.Controls.Add(this.txtSearchPatientID);
            this.pnlUpdatePatient.Controls.Add(this.lblPatientID);
            this.pnlUpdatePatient.Controls.Add(this.lblUpdateHeading);
            this.pnlUpdatePatient.Controls.Add(this.groupBox1);
            this.pnlUpdatePatient.Controls.Add(this.groupBox2);
            this.pnlUpdatePatient.Controls.Add(this.groupBox3);
            this.pnlUpdatePatient.Location = new System.Drawing.Point(0, 0);
            this.pnlUpdatePatient.Name = "pnlUpdatePatient";
            this.pnlUpdatePatient.Size = new System.Drawing.Size(982, 553);
            this.pnlUpdatePatient.TabIndex = 22;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox1.Controls.Add(this.rdoUpdateFemale);
            this.groupBox1.Controls.Add(this.rdoUpdateMale);
            this.groupBox1.Location = new System.Drawing.Point(338, 261);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(188, 36);
            this.groupBox1.TabIndex = 28;
            this.groupBox1.TabStop = false;
            // 
            // rdoUpdateFemale
            // 
            this.rdoUpdateFemale.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rdoUpdateFemale.AutoSize = true;
            this.rdoUpdateFemale.Location = new System.Drawing.Point(80, 10);
            this.rdoUpdateFemale.Name = "rdoUpdateFemale";
            this.rdoUpdateFemale.Size = new System.Drawing.Size(74, 20);
            this.rdoUpdateFemale.TabIndex = 24;
            this.rdoUpdateFemale.TabStop = true;
            this.rdoUpdateFemale.Text = "Female";
            this.rdoUpdateFemale.UseVisualStyleBackColor = true;
            // 
            // rdoUpdateMale
            // 
            this.rdoUpdateMale.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rdoUpdateMale.AutoSize = true;
            this.rdoUpdateMale.Location = new System.Drawing.Point(6, 10);
            this.rdoUpdateMale.Name = "rdoUpdateMale";
            this.rdoUpdateMale.Size = new System.Drawing.Size(58, 20);
            this.rdoUpdateMale.TabIndex = 23;
            this.rdoUpdateMale.TabStop = true;
            this.rdoUpdateMale.Text = "Male";
            this.rdoUpdateMale.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox2.Controls.Add(this.rdoUpdateFamilyNo);
            this.groupBox2.Controls.Add(this.rdoUpdateFamilyYes);
            this.groupBox2.Location = new System.Drawing.Point(338, 407);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(188, 36);
            this.groupBox2.TabIndex = 29;
            this.groupBox2.TabStop = false;
            // 
            // rdoUpdateFamilyNo
            // 
            this.rdoUpdateFamilyNo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rdoUpdateFamilyNo.AutoSize = true;
            this.rdoUpdateFamilyNo.Location = new System.Drawing.Point(67, 10);
            this.rdoUpdateFamilyNo.Name = "rdoUpdateFamilyNo";
            this.rdoUpdateFamilyNo.Size = new System.Drawing.Size(46, 20);
            this.rdoUpdateFamilyNo.TabIndex = 26;
            this.rdoUpdateFamilyNo.TabStop = true;
            this.rdoUpdateFamilyNo.Text = "No";
            this.rdoUpdateFamilyNo.UseVisualStyleBackColor = true;
            // 
            // rdoUpdateFamilyYes
            // 
            this.rdoUpdateFamilyYes.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rdoUpdateFamilyYes.AutoSize = true;
            this.rdoUpdateFamilyYes.Location = new System.Drawing.Point(6, 10);
            this.rdoUpdateFamilyYes.Name = "rdoUpdateFamilyYes";
            this.rdoUpdateFamilyYes.Size = new System.Drawing.Size(52, 20);
            this.rdoUpdateFamilyYes.TabIndex = 25;
            this.rdoUpdateFamilyYes.TabStop = true;
            this.rdoUpdateFamilyYes.Text = "Yes";
            this.rdoUpdateFamilyYes.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox3.Controls.Add(this.rdoUpdateActiveNo);
            this.groupBox3.Controls.Add(this.rdoUpdateActiveYes);
            this.groupBox3.Location = new System.Drawing.Point(338, 449);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(188, 36);
            this.groupBox3.TabIndex = 30;
            this.groupBox3.TabStop = false;
            // 
            // rdoUpdateActiveNo
            // 
            this.rdoUpdateActiveNo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rdoUpdateActiveNo.AutoSize = true;
            this.rdoUpdateActiveNo.Location = new System.Drawing.Point(67, 11);
            this.rdoUpdateActiveNo.Name = "rdoUpdateActiveNo";
            this.rdoUpdateActiveNo.Size = new System.Drawing.Size(46, 20);
            this.rdoUpdateActiveNo.TabIndex = 28;
            this.rdoUpdateActiveNo.TabStop = true;
            this.rdoUpdateActiveNo.Text = "No";
            this.rdoUpdateActiveNo.UseVisualStyleBackColor = true;
            // 
            // rdoUpdateActiveYes
            // 
            this.rdoUpdateActiveYes.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rdoUpdateActiveYes.AutoSize = true;
            this.rdoUpdateActiveYes.Location = new System.Drawing.Point(6, 11);
            this.rdoUpdateActiveYes.Name = "rdoUpdateActiveYes";
            this.rdoUpdateActiveYes.Size = new System.Drawing.Size(52, 20);
            this.rdoUpdateActiveYes.TabIndex = 27;
            this.rdoUpdateActiveYes.TabStop = true;
            this.rdoUpdateActiveYes.Text = "Yes";
            this.rdoUpdateActiveYes.UseVisualStyleBackColor = true;
            // 
            // UpdatePatientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(982, 553);
            this.Controls.Add(this.pnlUpdatePatient);
            this.Name = "UpdatePatientForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update Patient Information";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlUpdatePatient.ResumeLayout(false);
            this.pnlUpdatePatient.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblUpdateHeading;
        private System.Windows.Forms.Label lblPatientID;
        private System.Windows.Forms.TextBox txtSearchPatientID;
        private System.Windows.Forms.Button btnSearchPatient;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtUpdateName;
        private System.Windows.Forms.TextBox txtUpdateAge;
        private System.Windows.Forms.TextBox txtUpdateBMI;
        private System.Windows.Forms.TextBox txtUpdateGlucose;
        private System.Windows.Forms.TextBox txtUpdateBloodPressure;
        private System.Windows.Forms.Button btnUpdatePatient;
        private System.Windows.Forms.Button btnBackUpdate;
        private System.Windows.Forms.Panel pnlUpdatePatient;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdoUpdateFemale;
        private System.Windows.Forms.RadioButton rdoUpdateMale;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rdoUpdateFamilyNo;
        private System.Windows.Forms.RadioButton rdoUpdateFamilyYes;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton rdoUpdateActiveNo;
        private System.Windows.Forms.RadioButton rdoUpdateActiveYes;
    }
}