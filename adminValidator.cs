using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PayrollSystem
{
    public partial class adminValidator : Form
    {
        public adminValidator()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (adminBox1.Text == "mzanzi2026")
            {
                this.Hide();
                new adminForm().Show();
            }
            else
            {
                MessageBox.Show("Invalid Credentials");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmPayroll().Show();
        }
    }
}
