using Khin_Zaw_Oo_ADI.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Khin_Zaw_Oo_ADI
{
    public partial class LogInForm : Form
    {
        private StartPage sp;
        public LogInForm()
        {
            InitializeComponent();
        }
        public LogInForm(StartPage sp)
        {
            this.sp = sp;
            InitializeComponent();
        }

        private void LogInForm_Load(object sender, EventArgs e)
        {
            lblUserType.Text = Program.status;
        }

        private void back_link_Click(object sender, EventArgs e)
        {
            sp.Show();
            this.Close();
        }

        private void checkbox_showpassword_CheckedChanged(object sender, EventArgs e)
        {
            if(checkbox_showpassword.Checked)
            {
                txtpassword.PasswordChar = '\0';
                checkbox_showpassword.Text = "Hide Password";
            }
            else
            {
                txtpassword.PasswordChar = '⚝';
                checkbox_showpassword.Text = "Show Password";
            }
        }

        private void button_login_Click(object sender, EventArgs e)
        {
            // Validate input fields
            if (string.IsNullOrEmpty(txtusername.Text))
            {
                MessageBox.Show("Username is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Exit if username is empty
            }

            if (string.IsNullOrEmpty(txtpassword.Text))
            {
                MessageBox.Show("Password is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Exit if password is empty
            }

            // Use UFactory to create the appropriate user instance
            UFactory userFactory = new UFactory();
            User user = userFactory.RetrieveUser(Program.status);

            if (user == null)
            {
                MessageBox.Show("Invalid user type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Set the username and password
            user.Username = txtusername.Text;
            user.Password = txtpassword.Text;

            // Attempt to log in
            if (user.Login())
            {
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Program.name = user.Username;
                this.Hide();
                // Proceed to the next page or functionality
                switch(Program.status)
                {
                    case "Client":
                        ClientDashboard clientDashboard = new ClientDashboard();
                        clientDashboard.ShowDialog();
                        this.sp.Hide();
                        break;
                    case "Freelancer":
                        FreelancerDashboard freelancerDashboard = new FreelancerDashboard();
                        freelancerDashboard.ShowDialog();
                        this.sp.Hide();
                        break;
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password!", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
