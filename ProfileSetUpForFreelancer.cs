using Khin_Zaw_Oo_ADI.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Khin_Zaw_Oo_ADI
{
    public partial class ProfileSetUpForFreelancer : UserControl
    {
        private string _uploadedProfilePath;
        private string _uploadedPortfolioPath;
        public event EventHandler<string> ProfilePictureUploaded;
        public ProfileSetUpForFreelancer()
        {
            InitializeComponent();
            WireUpEvents();
        }
        private void WireUpEvents()
        {
            button_browse_portfolio.Click += BrowsePortfolio_Click;
            button_browse_profile.Click += BrowseProfile_Click;
            button_submit.Click += Submit_Click;
        }
        private void BrowsePortfolio_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Documents (*.pdf;*.docx)|*.pdf;*.docx";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    SaveFile(openFileDialog, "Portfolio", ref _uploadedPortfolioPath, lblportfolio);
                }
            }
        }

        private void BrowseProfile_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg;*.png;*.jpeg)|*.jpg;*.png;*.jpeg";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    SaveFile(openFileDialog, "Profile_Picture", ref _uploadedProfilePath, lblprofile);
                    ProfilePictureUploaded?.Invoke(this, _uploadedProfilePath);
                }
            }
        }

        private void SaveFile(OpenFileDialog dialog, string folderType, ref string targetPath, Label statusLabel)
        {
            try
            {
                string fileName = Path.GetFileName(dialog.FileName);
                string relativeFolder = @"..\..\" + folderType;
                string fullPath = Path.Combine(Path.GetFullPath(relativeFolder), fileName);

                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

                
                if (!File.Exists(fullPath))
                {
                    File.Copy(dialog.FileName, fullPath, false);
                }

                
                targetPath = Path.Combine(relativeFolder, fileName);
                statusLabel.Text = $"✅ {fileName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                try
                {
                    var freelancer = new Freelancer
                    {
                        Username = Program.name,
                        FacebookProfileLink = txtfb_link.Text,
                        InstagramProfileLink = txtinsta_link.Text,
                        Skills = txtskills.Text,
                        Expertise = txtexpertise.Text,
                        PastWork = txtpastwork.Text,
                        PortfolioPath = _uploadedPortfolioPath,
                        ProfilePath = _uploadedProfilePath
                    };

                    freelancer.SetupProfile();
                    MessageBox.Show("Profile setup successful! 🎉", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtfb_link.Text) ||
                string.IsNullOrWhiteSpace(txtinsta_link.Text) ||
                string.IsNullOrWhiteSpace(txtskills.Text) ||
                string.IsNullOrWhiteSpace(txtexpertise.Text) ||
                string.IsNullOrWhiteSpace(txtpastwork.Text) ||
                string.IsNullOrEmpty(_uploadedPortfolioPath) ||
                string.IsNullOrEmpty(_uploadedProfilePath))
            {
                MessageBox.Show("Please fill all fields and upload required files!","Warning",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ResetForm()
        {
            txtfb_link.Clear();
            txtinsta_link.Clear();
            txtskills.Clear();
            txtexpertise.Clear();
            txtpastwork.Clear();
            lblportfolio.Text = "➕ Add Portfolio";
            lblprofile.Text = "➕ Add Profile Picture";
            _uploadedPortfolioPath = null;
            _uploadedProfilePath = null;
        }

        private void button_submit_Click(object sender, EventArgs e)
        {

        }
    }
}
