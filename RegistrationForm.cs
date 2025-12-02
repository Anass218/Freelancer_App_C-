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
    public partial class RegistrationForm : Form
    {
        private StartPage sp;
        public RegistrationForm()
        {
            InitializeComponent();
            SetupEventHandlers();
        }
        public RegistrationForm(StartPage sp)
        {
            this.sp = sp;
            InitializeComponent();
            SetupEventHandlers();
        }
        private void SetupEventHandlers()
        {
            txtusername.TextChanged += (s, e) => ValidateUsername();
            txtpassword.TextChanged += (s, e) => ValidatePassword();
            txtconfirmpassword.TextChanged += (s, e) => ValidatePasswordMatch();
        }
        private void ValidateUsername()
        {
            var factory = new UFactory();
            var user = factory.RetrieveUser(Program.status);
            if (user != null && !string.IsNullOrEmpty(txtusername.Text))
            {
                user.Username = txtusername.Text;
                bool exists = user.UserExists();
                lblUsernameDuplicationError.Visible = exists;
            }
        }

        private void ValidatePassword()
        {
            bool isValid = User.ValidatePassword(txtpassword.Text);
            lblPasswordValidationError.Visible = !isValid;
            ValidatePasswordMatch();
        }

        private void ValidatePasswordMatch()
        {
            bool match = txtpassword.Text == txtconfirmpassword.Text;
            lblPasswordNotSameError.Visible = !match;
        }
        private void RegistrationForm_Load(object sender, EventArgs e)
        {
            lblHeading.Text= "Now you are going to register as a " + Program.status;
        }

        private void back_button_Click(object sender, EventArgs e)
        {
            sp.Show();
            this.Close();
        }

        private void CheckboxShowPasswords_CheckedChanged(object sender, EventArgs e)
        {
            // Use a standard password char if '⚝' causes rendering issues
            char passwordChar = checkbox_showpasswords.Checked ? '\0' : '•'; // Or '⚝' if intentional
            string checkboxText = checkbox_showpasswords.Checked ? "Hide Password" : "Show Password";

            // Update all password fields
            foreach (var textBox in new[] { txtpassword, txtconfirmpassword })
            {
                textBox.PasswordChar = passwordChar;
            }

            checkbox_showpasswords.Text = checkboxText;
        }

        private void register_button_Click(object sender, EventArgs e)
        {
            ValidateUsername();
            ValidatePassword();
            ValidatePasswordMatch();
            if (string.IsNullOrEmpty(txtusername.Text) || string.IsNullOrEmpty(txtpassword.Text) || string.IsNullOrEmpty(txtconfirmpassword.Text))
            {
                MessageBox.Show("Please fill all fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (lblUsernameDuplicationError.Visible ||
                lblPasswordValidationError.Visible ||
                lblPasswordNotSameError.Visible)
            {
                MessageBox.Show("Please correct the validation errors","Validation Error",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                return;
            }

            var factory = new UFactory();
            User user = factory.RetrieveUser(Program.status);

            if (user == null)
            {
                MessageBox.Show("Invalid user type","User Type Validation Error",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                return;
            }

            user.Username = txtusername.Text;
            user.Password = txtpassword.Text;

            try
            {
                if (user.Register())
                {
                    MessageBox.Show("Registration successful!","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    sp.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Registration failed. Please try again.","Failure",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration error: {ex.Message}","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
