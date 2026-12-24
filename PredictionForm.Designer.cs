namespace DiabetesRiskPrediction
{
    partial class PredictionForm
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
            this.lblPredictionHeading = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.txtBMI = new System.Windows.Forms.TextBox();
            this.txtGlucose = new System.Windows.Forms.TextBox();
            this.txtBloodPressure = new System.Windows.Forms.TextBox();
            this.btnPredict = new System.Windows.Forms.Button();
            this.btnClearPrediction = new System.Windows.Forms.Button();
            this.btnBackPrediction = new System.Windows.Forms.Button();
            this.lblRiskResult = new System.Windows.Forms.Label();
            this.pnlPrediction = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdoFamilyYes = new System.Windows.Forms.RadioButton();
            this.rdoFamilyNo = new System.Windows.Forms.RadioButton();
            this.pnlPrediction.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPredictionHeading
            // 
            this.lblPredictionHeading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPredictionHeading.AutoSize = true;
            this.lblPredictionHeading.BackColor = System.Drawing.Color.White;
            this.lblPredictionHeading.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPredictionHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPredictionHeading.ForeColor = System.Drawing.Color.Navy;
            this.lblPredictionHeading.Location = new System.Drawing.Point(289, 63);
            this.lblPredictionHeading.Name = "lblPredictionHeading";
            this.lblPredictionHeading.Size = new System.Drawing.Size(501, 40);
            this.lblPredictionHeading.TabIndex = 0;
            this.lblPredictionHeading.Text = "DIABETES RISK PREDICTION";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(343, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Patient ID:";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(388, 189);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Age:";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(387, 230);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "BMI:";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(310, 262);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(121, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Glucose Level:";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(301, 300);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(130, 20);
            this.label5.TabIndex = 5;
            this.label5.Text = "Blood Pressure:";
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(309, 335);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(122, 20);
            this.label6.TabIndex = 6;
            this.label6.Text = "Family History:";
            // 
            // txtPatientID
            // 
            this.txtPatientID.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPatientID.Location = new System.Drawing.Point(437, 150);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(275, 22);
            this.txtPatientID.TabIndex = 7;
            // 
            // txtAge
            // 
            this.txtAge.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAge.Location = new System.Drawing.Point(437, 187);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(275, 22);
            this.txtAge.TabIndex = 8;
            // 
            // txtBMI
            // 
            this.txtBMI.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtBMI.Location = new System.Drawing.Point(437, 228);
            this.txtBMI.Name = "txtBMI";
            this.txtBMI.Size = new System.Drawing.Size(275, 22);
            this.txtBMI.TabIndex = 9;
            // 
            // txtGlucose
            // 
            this.txtGlucose.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGlucose.Location = new System.Drawing.Point(437, 260);
            this.txtGlucose.Name = "txtGlucose";
            this.txtGlucose.Size = new System.Drawing.Size(275, 22);
            this.txtGlucose.TabIndex = 10;
            // 
            // txtBloodPressure
            // 
            this.txtBloodPressure.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtBloodPressure.Location = new System.Drawing.Point(437, 298);
            this.txtBloodPressure.Name = "txtBloodPressure";
            this.txtBloodPressure.Size = new System.Drawing.Size(275, 22);
            this.txtBloodPressure.TabIndex = 11;
            // 
            // btnPredict
            // 
            this.btnPredict.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPredict.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnPredict.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPredict.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPredict.ForeColor = System.Drawing.Color.White;
            this.btnPredict.Location = new System.Drawing.Point(296, 400);
            this.btnPredict.Name = "btnPredict";
            this.btnPredict.Size = new System.Drawing.Size(135, 30);
            this.btnPredict.TabIndex = 13;
            this.btnPredict.Text = "Predict Risk";
            this.btnPredict.UseVisualStyleBackColor = false;
            this.btnPredict.Click += new System.EventHandler(this.btnPredict_Click);
            // 
            // btnClearPrediction
            // 
            this.btnClearPrediction.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnClearPrediction.BackColor = System.Drawing.Color.LightGray;
            this.btnClearPrediction.FlatAppearance.BorderSize = 0;
            this.btnClearPrediction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearPrediction.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearPrediction.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnClearPrediction.Location = new System.Drawing.Point(450, 400);
            this.btnClearPrediction.Name = "btnClearPrediction";
            this.btnClearPrediction.Size = new System.Drawing.Size(135, 30);
            this.btnClearPrediction.TabIndex = 14;
            this.btnClearPrediction.Text = "Clear";
            this.btnClearPrediction.UseVisualStyleBackColor = false;
            this.btnClearPrediction.Click += new System.EventHandler(this.btnClearPrediction_Click);
            // 
            // btnBackPrediction
            // 
            this.btnBackPrediction.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnBackPrediction.BackColor = System.Drawing.Color.DimGray;
            this.btnBackPrediction.FlatAppearance.BorderSize = 0;
            this.btnBackPrediction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackPrediction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackPrediction.ForeColor = System.Drawing.Color.White;
            this.btnBackPrediction.Location = new System.Drawing.Point(603, 400);
            this.btnBackPrediction.Name = "btnBackPrediction";
            this.btnBackPrediction.Size = new System.Drawing.Size(195, 30);
            this.btnBackPrediction.TabIndex = 15;
            this.btnBackPrediction.Text = "Back to Dashboard";
            this.btnBackPrediction.UseVisualStyleBackColor = false;
            this.btnBackPrediction.Click += new System.EventHandler(this.btnBackPrediction_Click);
            // 
            // lblRiskResult
            // 
            this.lblRiskResult.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRiskResult.AutoSize = true;
            this.lblRiskResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRiskResult.Location = new System.Drawing.Point(362, 461);
            this.lblRiskResult.Name = "lblRiskResult";
            this.lblRiskResult.Size = new System.Drawing.Size(329, 25);
            this.lblRiskResult.TabIndex = 16;
            this.lblRiskResult.Text = "Prediction Result: Not Calculated";
            // 
            // pnlPrediction
            // 
            this.pnlPrediction.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPrediction.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlPrediction.Controls.Add(this.lblRiskResult);
            this.pnlPrediction.Controls.Add(this.btnBackPrediction);
            this.pnlPrediction.Controls.Add(this.btnClearPrediction);
            this.pnlPrediction.Controls.Add(this.btnPredict);
            this.pnlPrediction.Controls.Add(this.txtBloodPressure);
            this.pnlPrediction.Controls.Add(this.txtGlucose);
            this.pnlPrediction.Controls.Add(this.txtBMI);
            this.pnlPrediction.Controls.Add(this.txtAge);
            this.pnlPrediction.Controls.Add(this.txtPatientID);
            this.pnlPrediction.Controls.Add(this.label6);
            this.pnlPrediction.Controls.Add(this.label5);
            this.pnlPrediction.Controls.Add(this.label4);
            this.pnlPrediction.Controls.Add(this.label3);
            this.pnlPrediction.Controls.Add(this.label2);
            this.pnlPrediction.Controls.Add(this.label1);
            this.pnlPrediction.Controls.Add(this.lblPredictionHeading);
            this.pnlPrediction.Controls.Add(this.groupBox1);
            this.pnlPrediction.Location = new System.Drawing.Point(0, 0);
            this.pnlPrediction.Name = "pnlPrediction";
            this.pnlPrediction.Size = new System.Drawing.Size(982, 553);
            this.pnlPrediction.TabIndex = 17;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox1.Controls.Add(this.rdoFamilyNo);
            this.groupBox1.Controls.Add(this.rdoFamilyYes);
            this.groupBox1.Location = new System.Drawing.Point(437, 326);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(274, 36);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            // 
            // rdoFamilyYes
            // 
            this.rdoFamilyYes.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rdoFamilyYes.AutoSize = true;
            this.rdoFamilyYes.Location = new System.Drawing.Point(6, 10);
            this.rdoFamilyYes.Name = "rdoFamilyYes";
            this.rdoFamilyYes.Size = new System.Drawing.Size(52, 20);
            this.rdoFamilyYes.TabIndex = 18;
            this.rdoFamilyYes.TabStop = true;
            this.rdoFamilyYes.Text = "Yes";
            this.rdoFamilyYes.UseVisualStyleBackColor = true;
            // 
            // rdoFamilyNo
            // 
            this.rdoFamilyNo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rdoFamilyNo.AutoSize = true;
            this.rdoFamilyNo.Location = new System.Drawing.Point(64, 10);
            this.rdoFamilyNo.Name = "rdoFamilyNo";
            this.rdoFamilyNo.Size = new System.Drawing.Size(46, 20);
            this.rdoFamilyNo.TabIndex = 19;
            this.rdoFamilyNo.TabStop = true;
            this.rdoFamilyNo.Text = "No";
            this.rdoFamilyNo.UseVisualStyleBackColor = true;
            // 
            // PredictionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(982, 553);
            this.Controls.Add(this.pnlPrediction);
            this.Name = "PredictionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Diabetes Risk Prediction";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlPrediction.ResumeLayout(false);
            this.pnlPrediction.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblPredictionHeading;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.TextBox txtBMI;
        private System.Windows.Forms.TextBox txtGlucose;
        private System.Windows.Forms.TextBox txtBloodPressure;
        private System.Windows.Forms.Button btnPredict;
        private System.Windows.Forms.Button btnClearPrediction;
        private System.Windows.Forms.Button btnBackPrediction;
        private System.Windows.Forms.Label lblRiskResult;
        private System.Windows.Forms.Panel pnlPrediction;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdoFamilyNo;
        private System.Windows.Forms.RadioButton rdoFamilyYes;
    }
}