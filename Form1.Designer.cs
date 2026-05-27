namespace PayrollSystem
{
    partial class frmPayroll
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lol = new Label();
            lol3 = new Label();
            lol2 = new Label();
            txtName = new TextBox();
            txtHours = new TextBox();
            btnExit = new Button();
            btnReset = new Button();
            btnCalculate = new Button();
            lblGrossPay = new Label();
            lblPaye = new Label();
            lblUif = new Label();
            lblMembership = new Label();
            lblTotalDeductions = new Label();
            lblNetPay = new Label();
            txtDependents = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            prgLoading = new ProgressBar();
            lblStatus = new Label();
            radSaveYes = new RadioButton();
            groupBox1 = new GroupBox();
            radSaveNo = new RadioButton();
            lstHistory = new ListBox();
            label8 = new Label();
            checkBox1 = new CheckBox();
            lstPaid = new ListBox();
            label9 = new Label();
            label10 = new Label();
            lstTax = new ListBox();
            button1 = new Button();
            adminBox = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(11, 8);
            label1.Name = "label1";
            label1.Size = new Size(279, 24);
            label1.TabIndex = 0;
            label1.Text = "Mzanzi Tech contractors payroll system";
            // 
            // lol
            // 
            lol.AutoSize = true;
            lol.Font = new Font("Felix Titling", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lol.Location = new Point(12, 43);
            lol.Name = "lol";
            lol.Size = new Size(161, 14);
            lol.TabIndex = 1;
            lol.Text = "Contractors Name:";
            // 
            // lol3
            // 
            lol3.AutoSize = true;
            lol3.Font = new Font("Felix Titling", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lol3.Location = new Point(12, 96);
            lol3.Name = "lol3";
            lol3.Size = new Size(100, 14);
            lol3.TabIndex = 2;
            lol3.Text = "Dependents:";
            lol3.Click += label2_Click;
            // 
            // lol2
            // 
            lol2.AutoSize = true;
            lol2.Font = new Font("Felix Titling", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lol2.Location = new Point(13, 68);
            lol2.Name = "lol2";
            lol2.Size = new Size(59, 14);
            lol2.TabIndex = 3;
            lol2.Text = "Hours:";
            // 
            // txtName
            // 
            txtName.Location = new Point(179, 39);
            txtName.Name = "txtName";
            txtName.Size = new Size(134, 23);
            txtName.TabIndex = 4;
            txtName.KeyPress += txtName_KeyPress;
            // 
            // txtHours
            // 
            txtHours.Location = new Point(179, 64);
            txtHours.Name = "txtHours";
            txtHours.Size = new Size(134, 23);
            txtHours.TabIndex = 5;
            txtHours.TextChanged += txtHours_TextChanged;
            txtHours.KeyPress += txtHours_KeyPress;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.White;
            btnExit.Location = new Point(11, 229);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(83, 25);
            btnExit.TabIndex = 8;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click_1;
            btnExit.MouseEnter += btnExit_MouseEnter;
            btnExit.MouseLeave += btnExit_MouseLeave;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.White;
            btnReset.Location = new Point(100, 229);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(83, 25);
            btnReset.TabIndex = 9;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            btnReset.MouseEnter += btnReset_MouseEnter;
            btnReset.MouseLeave += btnReset_MouseLeave;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.White;
            btnCalculate.Location = new Point(189, 229);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(83, 25);
            btnCalculate.TabIndex = 10;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += button4_Click;
            btnCalculate.MouseEnter += btnCalculate_MouseEnter;
            btnCalculate.MouseLeave += btnCalculate_MouseLeave;
            // 
            // lblGrossPay
            // 
            lblGrossPay.BackColor = Color.White;
            lblGrossPay.BorderStyle = BorderStyle.Fixed3D;
            lblGrossPay.Location = new Point(427, 35);
            lblGrossPay.Name = "lblGrossPay";
            lblGrossPay.Size = new Size(100, 23);
            lblGrossPay.TabIndex = 11;
            lblGrossPay.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPaye
            // 
            lblPaye.BackColor = Color.White;
            lblPaye.BorderStyle = BorderStyle.Fixed3D;
            lblPaye.Location = new Point(427, 60);
            lblPaye.Name = "lblPaye";
            lblPaye.Size = new Size(100, 23);
            lblPaye.TabIndex = 12;
            lblPaye.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUif
            // 
            lblUif.BackColor = Color.White;
            lblUif.BorderStyle = BorderStyle.Fixed3D;
            lblUif.Location = new Point(427, 85);
            lblUif.Name = "lblUif";
            lblUif.Size = new Size(100, 23);
            lblUif.TabIndex = 13;
            lblUif.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMembership
            // 
            lblMembership.BackColor = Color.White;
            lblMembership.BorderStyle = BorderStyle.Fixed3D;
            lblMembership.Location = new Point(427, 109);
            lblMembership.Name = "lblMembership";
            lblMembership.Size = new Size(100, 23);
            lblMembership.TabIndex = 14;
            lblMembership.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalDeductions
            // 
            lblTotalDeductions.BackColor = Color.White;
            lblTotalDeductions.BorderStyle = BorderStyle.Fixed3D;
            lblTotalDeductions.Location = new Point(427, 135);
            lblTotalDeductions.Name = "lblTotalDeductions";
            lblTotalDeductions.Size = new Size(100, 23);
            lblTotalDeductions.TabIndex = 15;
            lblTotalDeductions.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNetPay
            // 
            lblNetPay.BackColor = Color.White;
            lblNetPay.BorderStyle = BorderStyle.Fixed3D;
            lblNetPay.Location = new Point(427, 160);
            lblNetPay.Name = "lblNetPay";
            lblNetPay.Size = new Size(100, 23);
            lblNetPay.TabIndex = 16;
            lblNetPay.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtDependents
            // 
            txtDependents.Location = new Point(179, 88);
            txtDependents.Name = "txtDependents";
            txtDependents.Size = new Size(134, 23);
            txtDependents.TabIndex = 17;
            txtDependents.KeyPress += txtDependents_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(325, 39);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 18;
            label2.Text = "Gross Pay:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(325, 62);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 19;
            label3.Text = "PAYE:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(325, 88);
            label4.Name = "label4";
            label4.Size = new Size(29, 15);
            label4.TabIndex = 20;
            label4.Text = "UIF:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(325, 112);
            label5.Name = "label5";
            label5.Size = new Size(103, 15);
            label5.TabIndex = 21;
            label5.Text = "Membership Fee:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(325, 137);
            label6.Name = "label6";
            label6.Size = new Size(103, 15);
            label6.TabIndex = 22;
            label6.Text = "Total Deductions:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(325, 164);
            label7.Name = "label7";
            label7.Size = new Size(53, 15);
            label7.TabIndex = 23;
            label7.Text = "Net Pay:";
            // 
            // prgLoading
            // 
            prgLoading.Location = new Point(278, 231);
            prgLoading.Name = "prgLoading";
            prgLoading.Size = new Size(249, 23);
            prgLoading.Style = ProgressBarStyle.Continuous;
            prgLoading.TabIndex = 24;
            prgLoading.Visible = false;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(278, 203);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 25);
            lblStatus.TabIndex = 25;
            // 
            // radSaveYes
            // 
            radSaveYes.AutoSize = true;
            radSaveYes.Location = new Point(10, 13);
            radSaveYes.Name = "radSaveYes";
            radSaveYes.Size = new Size(162, 19);
            radSaveYes.TabIndex = 26;
            radSaveYes.TabStop = true;
            radSaveYes.Text = "Generate Digital Pay Slip";
            radSaveYes.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radSaveNo);
            groupBox1.Controls.Add(radSaveYes);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 122);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(240, 57);
            groupBox1.TabIndex = 28;
            groupBox1.TabStop = false;
            groupBox1.Text = "Record Keeping";
            // 
            // radSaveNo
            // 
            radSaveNo.AutoSize = true;
            radSaveNo.Location = new Point(10, 31);
            radSaveNo.Name = "radSaveNo";
            radSaveNo.Size = new Size(127, 19);
            radSaveNo.TabIndex = 28;
            radSaveNo.TabStop = true;
            radSaveNo.Text = "Show Results Only";
            radSaveNo.UseVisualStyleBackColor = true;
            // 
            // lstHistory
            // 
            lstHistory.FormattingEnabled = true;
            lstHistory.Location = new Point(533, 35);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(149, 229);
            lstHistory.TabIndex = 29;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(533, 12);
            label8.Name = "label8";
            label8.Size = new Size(108, 17);
            label8.TabIndex = 30;
            label8.Text = "Session History:";
            // 
            // checkBox1
            // 
            checkBox1.Appearance = Appearance.Button;
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(427, 280);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(93, 25);
            checkBox1.TabIndex = 31;
            checkBox1.Text = "Theme Toggle";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // lstPaid
            // 
            lstPaid.FormattingEnabled = true;
            lstPaid.Location = new Point(174, 260);
            lstPaid.Name = "lstPaid";
            lstPaid.Size = new Size(116, 19);
            lstPaid.TabIndex = 32;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(11, 260);
            label9.Name = "label9";
            label9.Size = new Size(161, 17);
            label9.TabIndex = 33;
            label9.Text = "Total Paid to Employees:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(13, 287);
            label10.Name = "label10";
            label10.Size = new Size(125, 17);
            label10.TabIndex = 34;
            label10.Text = "Total Tax Collected";
            // 
            // lstTax
            // 
            lstTax.FormattingEnabled = true;
            lstTax.Location = new Point(174, 287);
            lstTax.Name = "lstTax";
            lstTax.Size = new Size(116, 19);
            lstTax.TabIndex = 35;
            // 
            // button1
            // 
            button1.Location = new Point(607, 281);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 36;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // adminBox
            // 
            adminBox.Location = new Point(526, 281);
            adminBox.Name = "adminBox";
            adminBox.Size = new Size(75, 23);
            adminBox.TabIndex = 37;
            adminBox.Text = "Admin";
            adminBox.UseVisualStyleBackColor = true;
            adminBox.Click += button4_Click_1;
            // 
            // frmPayroll
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(688, 309);
            Controls.Add(adminBox);
            Controls.Add(button1);
            Controls.Add(lstTax);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(lstPaid);
            Controls.Add(checkBox1);
            Controls.Add(label8);
            Controls.Add(lstHistory);
            Controls.Add(groupBox1);
            Controls.Add(lblStatus);
            Controls.Add(prgLoading);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtDependents);
            Controls.Add(lblNetPay);
            Controls.Add(lblTotalDeductions);
            Controls.Add(lblMembership);
            Controls.Add(lblUif);
            Controls.Add(lblPaye);
            Controls.Add(lblGrossPay);
            Controls.Add(btnCalculate);
            Controls.Add(btnReset);
            Controls.Add(btnExit);
            Controls.Add(txtHours);
            Controls.Add(txtName);
            Controls.Add(lol2);
            Controls.Add(lol3);
            Controls.Add(lol);
            Controls.Add(label1);
            Name = "frmPayroll";
            Text = "Payroll System";
            Load += frmPayroll_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lol;
        //private Label txtDependents;
        private Label lol3;
        private Label lol2;
        private TextBox txtName;
        private TextBox txtHours;
        private Button button2;
        private Button button3;
        private Button btnExit;
        private Button btnReset;
        private Button btnCalculate;
        private Label lblGrossPay;
        private Label lblPaye;
        private Label lblUif;
        private Label lblMembership;
        private Label lblTotalDeductions;
        private Label lblNetPay;
        private TextBox txtDependents;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private ProgressBar prgLoading;
        private Label lblStatus;
        private RadioButton radSaveYes;
        private GroupBox groupBox1;
        private RadioButton radSaveNo;
        private ListBox lstHistory;
        private Label label8;
        private CheckBox checkBox1;
        private ListBox lstPaid;
        private Label label9;
        private Label label10;
        private ListBox lstTax;
        private Button button1;
        private Button adminBox;
    }
}
