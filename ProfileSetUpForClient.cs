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
    public partial class ProfileSetUpForClient : UserControl
    {
        private string _uploadedFilePath;

        // Event to notify when profile picture is uploaded
        public event EventHandler<string> ProfilePictureUploaded;

        // UI controls
        private Label lblFacebook;
        private TextBox txtFacebook;
        private Label lblInstagram;
        private TextBox txtInstagram;
        private Button btnUpload;
        private Label lblFile;
        private Button btnSubmit;

        public ProfileSetUpForClient()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Size = new Size(955, 643);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.BackColor = Color.FromArgb(245, 250, 255);

            Panel waveHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(955, 80),
                BackColor = Color.FromArgb(120, 160, 255)
            };
            waveHeader.Paint += (s, e) =>
            {
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    waveHeader.ClientRectangle, Color.FromArgb(120, 160, 255), Color.FromArgb(245, 250, 255), 90F))
                {
                    e.Graphics.FillRectangle(brush, waveHeader.ClientRectangle);
                }
            };
            this.Controls.Add(waveHeader);

            lblFacebook = new Label
            {
                AutoSize = true,
                Location = new Point(80, 120),
                Text = "🌐 Facebook Profile Link:",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(70, 130, 180)
            };
            this.Controls.Add(lblFacebook);

            txtFacebook = new TextBox
            {
                Location = new Point(280, 117),
                Size = new Size(350, 35),
                Font = new Font("Segoe UI", 11F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(47, 79, 79),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5)
            };
            txtFacebook.Paint += (s, e) => { e.Graphics.DrawRectangle(new Pen(Color.FromArgb(135, 206, 235), 2), 0, 0, txtFacebook.Width - 1, txtFacebook.Height - 1); };
            this.Controls.Add(txtFacebook);

            lblInstagram = new Label
            {
                AutoSize = true,
                Location = new Point(80, 180),
                Text = "📸 Instagram Profile Link:",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(70, 130, 180)
            };
            this.Controls.Add(lblInstagram);

            txtInstagram = new TextBox
            {
                Location = new Point(280, 177),
                Size = new Size(350, 35),
                Font = new Font("Segoe UI", 11F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(47, 79, 79),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5)
            };
            txtInstagram.Paint += (s, e) => { e.Graphics.DrawRectangle(new Pen(Color.FromArgb(135, 206, 235), 2), 0, 0, txtInstagram.Width - 1, txtInstagram.Height - 1); };
            this.Controls.Add(txtInstagram);

            btnUpload = new Button
            {
                Location = new Point(80, 250),
                Size = new Size(180, 45),
                Text = "📷 Upload Picture",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 149, 237),
                ForeColor = Color.White,
                FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.FromArgb(65, 105, 225) }
            };
            btnUpload.Click += BtnUpload_Click;
            this.Controls.Add(btnUpload);

            lblFile = new Label
            {
                AutoSize = true,
                Location = new Point(280, 260),
                Text = "➕ Add File",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(47, 79, 79)
            };
            this.Controls.Add(lblFile);

            btnSubmit = new Button
            {
                Location = new Point(387, 340),
                Size = new Size(180, 45),
                Text = "🚀 Submit",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 179, 113),
                ForeColor = Color.White,
                FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.FromArgb(46, 139, 87) }
            };
            btnSubmit.Click += BtnSubmit_Click;
            this.Controls.Add(btnSubmit);

            this.Load += ProfileSetUpForClient_Load;
        }

        private void ProfileSetUpForClient_Load(object sender, EventArgs e)
        {
            lblFile.Text = "➕ Add File";
        }

        private void BtnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg;*.png;*.jpeg)|*.jpg;*.png;*.jpeg";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileName = Path.GetFileName(openFileDialog.FileName);
                    string relativeFolder = @"..\..\Profile_Picture";
                    string fullFolderPath = Path.GetFullPath(relativeFolder);
                    Directory.CreateDirectory(fullFolderPath);

                    string destinationPath = Path.Combine(fullFolderPath, fileName);

                    try
                    {
                        if (!File.Exists(destinationPath))
                        {
                            File.Copy(openFileDialog.FileName, destinationPath, false);
                        }
                        _uploadedFilePath = Path.Combine(relativeFolder, fileName);
                        lblFile.Text = $"✅ File uploaded: {fileName}";
                        ProfilePictureUploaded?.Invoke(this, _uploadedFilePath);
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"An error occurred while copying the file: {ex.Message}", "Error",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFacebook.Text) ||
                string.IsNullOrEmpty(txtInstagram.Text) ||
                lblFile.Text == "➕ Add File")
            {
                MessageBox.Show("Please fill in all fields and upload a profile picture 🌟",
                    "Oops!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Client client = new Client
                {
                    Username = Program.name, // Use Program.name as username source
                    FacebookProfileLink = txtFacebook.Text,
                    InstagramProfileLink = txtInstagram.Text,
                    UploadProfilePath = _uploadedFilePath
                };

                client.SetupProfile();

                MessageBox.Show("Profile setup successfully! 🎉",
                    "Yay!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message} 😢",
                    "Uh-oh!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            txtFacebook.Text = "";
            txtInstagram.Text = "";
            lblFile.Text = "➕ Add File";
            _uploadedFilePath = null;
        }
    }
}
