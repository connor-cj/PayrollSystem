using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PayrollSystem
{
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (userBox.Text == "admin" && passBox.Text == "mzanzi2026")
            {
                this.Hide();
                new frmPayroll().Show();
            }
            else
            {
                MessageBox.Show("Invalid Credentials");
            }
        }

        private void passBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
