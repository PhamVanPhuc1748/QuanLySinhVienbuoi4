using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace buoi4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // If both fields are empty, just focus the username box
            if (string.IsNullOrWhiteSpace(txtusername.Text) && string.IsNullOrWhiteSpace(txtpass.Text))
            {
                txtusername.Focus();
                return;
            }

            // Ask user whether they want to cancel and close the app
            var confirm = MessageBox.Show(
                "Do you want to cancel the login and close the application?",
                "Confirm Cancel",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                // Close the application
                Application.Exit();
                return;
            }

            // If user chooses No, clear the inputs and focus the username box
            txtusername.Clear();
            txtpass.Clear();
            txtusername.Focus();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            var user = txtusername.Text?.Trim();

            if (string.IsNullOrEmpty(user))
            {
                MessageBox.Show("Please enter a username.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtusername.Focus();
                return;
            }

            // Try to find an existing chaomungcs form
            var welcomeForm = Application.OpenForms.OfType<chaomungcs>().FirstOrDefault();

            if (welcomeForm == null)
            {
                welcomeForm = new chaomungcs();
            }

            // Set the user label and show the welcome form
            welcomeForm.SetUser(user);
            welcomeForm.Show();

            // Optionally hide the login form
            this.Hide();
        }
    }
}