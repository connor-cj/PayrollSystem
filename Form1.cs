using System.Globalization;

namespace PayrollSystem
{
    public partial class frmPayroll : Form
    {
        private const double HOURLY_RATE = 950.00;
        private const double UIF_RATE = 0.01;
        private const double MEMBERSHIP_RATE = 0.13;
        private const double PAYE_TAX_RATE = 0.25;
        private const double DEPENDENT_REDUCTION_RATE = 0.0575;
        double totalPayoutByCompany = 0;
        double totalTaxByCompany = 0;
        public frmPayroll()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtHours.Clear();
            txtDependents.Clear();
            lstPaid.Items.Clear();
            lstTax.Items.Clear();
            lblGrossPay.Text = lblPaye.Text = lblUif.Text =
            lblMembership.Text = lblTotalDeductions.Text = lblNetPay.Text = "";
            lblStatus.Visible = false;
        }
        private async void button4_Click(object sender, EventArgs e)
        {
            lstPaid.Items.Clear();
            lstTax.Items.Clear();
            string[] statusMessages = { "Fetching contractor rates...", "Calculating PAYE tax...", "Verifying membership status...", "Finalizing net pay..." };
            if (!radSaveYes.Checked && !radSaveNo.Checked)
            {
                MessageBox.Show("Please select whether you would like to generate a digital pay slip before calculating.",
                                "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (double.TryParse(txtHours.Text, out double hoursWorked)
                && int.TryParse(txtDependents.Text, out int dependents)
                && (!string.IsNullOrWhiteSpace(txtName.Text))
                && hoursWorked >= 0
                && dependents >= 0
                && dependents <= 10
                && hoursWorked <= 168
                )
            {
                prgLoading.Value = 0;
                prgLoading.Visible = true;
                btnCalculate.Enabled = false;
                lblStatus.Visible = true;
                for (int i = 1; i <= 4; i++)
                {
                    await Task.Delay(1000);
                    prgLoading.Value = i * 25;
                    lblStatus.Text = statusMessages[i - 1];
                }

                double grossPay = hoursWorked * HOURLY_RATE;
                double uifDeduction = grossPay * UIF_RATE;


                double taxBase = grossPay - (grossPay * DEPENDENT_REDUCTION_RATE * dependents);
                double payeDeduction = taxBase * PAYE_TAX_RATE;

                double membershipFee = grossPay * MEMBERSHIP_RATE;
                double totalDeductions = uifDeduction + payeDeduction + membershipFee;
                double netPay = grossPay - totalDeductions;


                lblGrossPay.Text = grossPay.ToString("C", new CultureInfo("en-ZA"));
                lblPaye.Text = payeDeduction.ToString("C", new CultureInfo("en-ZA"));
                lblUif.Text = uifDeduction.ToString("C", new CultureInfo("en-ZA"));
                lblMembership.Text = membershipFee.ToString("C", new CultureInfo("en-ZA"));
                lblTotalDeductions.Text = totalDeductions.ToString("C", new CultureInfo("en-ZA"));
                lblNetPay.Text = netPay.ToString("C", new CultureInfo("en-ZA"));
                prgLoading.Visible = false;
                btnCalculate.Enabled = true;
                lstHistory.Items.Add($"{txtName.Text} - Net: {lblNetPay.Text}");

                totalPayoutByCompany += netPay;
                totalTaxByCompany += payeDeduction;

                lstPaid.Items.Add("Gross: " + totalPayoutByCompany.ToString("C", new CultureInfo("en-ZA")));
                lstTax.Items.Add("Tax: " + totalTaxByCompany.ToString("C", new CultureInfo("en-ZA")));
                System.Media.SystemSounds.Hand.Play();
                if (radSaveYes.Checked)
                {
                    //SavePaySlipToFile();
                    PromptAndSaveFile();
                }
            }
            else
            {
                MessageBox.Show("Please enter valid values" +
                    "\nHours must be positive or 0\nDependents must be between 0 and 10" +
                    "\nName must be letters" +
                    "\nHours and dependents must be numerical values" +
                    "\nHours must be between 0 and 168"

                    );
            }
        }
        private void txtDependents_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {

                e.Handled = true;
            }
        }

        private void txtHours_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }


            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }
        private void btnCalculate_MouseEnter(object sender, EventArgs e)
        {
            btnCalculate.BackColor = Color.CornflowerBlue;
        }

        private void btnCalculate_MouseLeave(object sender, EventArgs e)
        {
            btnCalculate.BackColor = Color.White;
        }

        private void btnReset_MouseEnter(object sender, EventArgs e)
        {
            btnReset.BackColor = Color.Yellow;
        }

        private void btnReset_MouseLeave(object sender, EventArgs e)
        {
            btnReset.BackColor = Color.White;
        }

        private void btnExit_MouseEnter(object sender, EventArgs e)
        {
            btnExit.BackColor = Color.Orange;
        }

        private void btnExit_MouseLeave(object sender, EventArgs e)
        {
            btnExit.BackColor = Color.White;
        }

        private void PromptAndSaveFile()
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Title = "Save Contractor Pay Slip";
            sfd.FileName = $"PaySlip_{txtName.Text}.txt"; // Default filename
            sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"; // File types
            sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string content = "==========================================\n" +
                                 "      MZANSI TECH CONTRACTORS PAY SLIP    \n" +
                                 "==========================================\n" +
                                 $"Date: {DateTime.Now:F}\n" +
                                 $"Contractor: {txtName.Text}\n" +
                                 $"Hours Worked: {txtHours.Text}\n" +
                                 "------------------------------------------\n" +
                                 $"Gross Pay: {lblGrossPay.Text}\n" +
                                 $"PAYE Tax: {lblPaye.Text}\n" +
                                 $"UIF: {lblUif.Text}\n" +
                                 $"Membership: {lblMembership.Text}\n" +
                                 "------------------------------------------\n" +
                                 $"NET PAY: {lblNetPay.Text}\n" +
                                 "==========================================";

                    System.IO.File.WriteAllText(sfd.FileName, content);

                    MessageBox.Show("Pay slip saved successfully!", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not save the file: " + ex.Message);
                }
            }
        }













        //Useless but needed for form to work
        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
        private void txtHours_TextChanged(object sender, EventArgs e)
        {

        }
        private void frmPayroll_Load(object sender, EventArgs e)
        {

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {

        }
        private int currentThemeIndex = 0;

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            currentThemeIndex = (currentThemeIndex + 1) % 3;

            ApplyTheme(currentThemeIndex);
        }

        private void ApplyTheme(int themeIndex)
        {
            switch (themeIndex)
            {
                case 0: 
                    this.BackColor = Color.Gray;
                    checkBox1.BackColor = Color.Gray;
                    break;
                case 1:
                    this.BackColor = Color.Pink;
                    checkBox1.BackColor = Color.Pink;
                    break;
                case 2: 
                    this.BackColor = Color.FromArgb(153, 180, 209);
                    checkBox1.BackColor = Color.White;    
                    break;
            }
        }






    private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            new loginForm().Show();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            new adminValidator().Show();
        }

        private void button4_Click_2(object sender, EventArgs e)
        {
           
        }
    }
}
