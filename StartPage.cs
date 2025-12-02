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
    public partial class StartPage : Form
    {
        public StartPage()
        {
            InitializeComponent();
        }

        private void radClient_CheckedChanged(object sender, EventArgs e)
        {
            Program.status = "Client";
        }

        private void radFreelancer_CheckedChanged(object sender, EventArgs e)
        {
            Program.status = "Freelancer";
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (!IsProfileSelected())
            {
                ShowProfileSelectionError();
                return;
            }

            ShowRegistrationForm();
        }

        // --------------------------
        // Helper Methods
        // --------------------------
        private bool IsProfileSelected() => radClient.Checked || radFreelancer.Checked;

        private void ShowRegistrationForm()
        {
            using (var registrationForm = new RegistrationForm(this))
            {
                Hide();
                registrationForm.ShowDialog();
                Show();
            }
        }

        private void ShowProfileSelectionError()
        {
            const string errorMessage = "Required to Choose Profile!!!";
            const string errorTitle = "Choose Profile First";
            MessageBox.Show(errorMessage, errorTitle,
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (radClient.Checked || radFreelancer.Checked)
            {
                LogInForm form = new LogInForm(this);
                this.Hide();
                form.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Required to Choose Profile!!!", "Choose Profile First", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
