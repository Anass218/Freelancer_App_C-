using Guna.UI2.WinForms;
using Khin_Zaw_Oo_ADI.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Khin_Zaw_Oo_ADI
{
    public partial class OngoingProjects : UserControl
    {
        public OngoingProjects()
        {
            InitializeComponent();
            LoadProjects();
        }

        private void OngoingProjects_Load(object sender, EventArgs e)
        {

        }
        private void LoadProjects()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();
                int freelancerId = new Proposal().GetFreelancerId(Program.name);

                using (var reader = ProjectManager.GetOngoingProjects(freelancerId))
                {
                    if (reader != null && reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            // Main project card
                            var panel = new Guna2Panel
                            {
                                Size = new Size(650, 250),
                                Margin = new Padding(20),
                                BorderColor = Color.FromArgb(225, 225, 225),
                                BorderRadius = 15,
                                BorderThickness = 1,
                                FillColor = Color.White,
                                ShadowDecoration = {
                                    Color = Color.FromArgb(220, 220, 220),
                                    Depth = 12,
                                    Enabled = true
                                }
                            };

                            // Header section
                            var headerPanel = new Guna2Panel
                            {
                                Size = new Size(680, 40),
                                Location = new Point(20, 15),
                                FillColor = Color.Transparent
                            };

                            var lblClient = new Guna2HtmlLabel
                            {
                                Text = $"<b>Client: {reader["client_name"]}</b>",
                                Location = new Point(0, 5),
                                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                                ForeColor = Color.FromArgb(64, 64, 64),
                                AutoSize = true
                            };

                            // Social links
                            var socialPanel = new Guna2Panel
                            {
                                Location = new Point(200, 0),
                                Size = new Size(480, 35),
                                FillColor = Color.Transparent
                            };

                            var linkFacebook = new LinkLabel
                            {
                                Text = "🌐 Facebook Profile",
                                Location = new Point(0, 5),
                                AutoSize = true,
                                Tag = reader["facebook_profile_link"].ToString(),
                                LinkColor = Color.FromArgb(66, 103, 178),
                                VisitedLinkColor = Color.FromArgb(66, 103, 178),
                                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                                Cursor = Cursors.Hand
                            };
                            linkFacebook.LinkClicked += SocialLink_Click;

                            var linkInstagram = new LinkLabel
                            {
                                Text = "📷 Instagram Profile",
                                Location = new Point(150, 5),
                                AutoSize = true,
                                Tag = reader["instagram_profile_link"].ToString(),
                                LinkColor = Color.FromArgb(225, 48, 108),
                                VisitedLinkColor = Color.FromArgb(225, 48, 108),
                                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                                Cursor = Cursors.Hand
                            };
                            linkInstagram.LinkClicked += SocialLink_Click;

                            socialPanel.Controls.Add(linkFacebook);
                            socialPanel.Controls.Add(linkInstagram);

                            headerPanel.Controls.Add(lblClient);
                            headerPanel.Controls.Add(socialPanel);

                            // Project details
                            var detailsPanel = new Guna2Panel
                            {
                                Location = new Point(20, 70),
                                Size = new Size(450, 150),
                                FillColor = Color.FromArgb(248, 249, 250),
                                BorderRadius = 10
                            };

                            var txtDetails = new Guna2HtmlLabel
                            {
                                Text = $"<b>Project:</b> {reader["project_name"]}<br>" +
                                       $"<b>Description:</b> {reader["project_description"]}<br>" +
                                       $"<b>Deadline:</b> {Convert.ToDateTime(reader["project_deadline"]):dd MMM yyyy}<br>" +
                                       $"<b>Budget:</b> {Convert.ToDouble(reader["project_budget"]):C}",
                                Location = new Point(15, 15),
                                AutoSize = false,
                                Size = new Size(420, 120),
                                Font = new Font("Segoe UI", 10),
                                ForeColor = Color.FromArgb(73, 80, 87),
                                IsContextMenuEnabled = false
                            };

                            detailsPanel.Controls.Add(txtDetails);

                            // Action buttons
                            var buttonPanel = new Guna2Panel
                            {
                                Location = new Point(490, 70),
                                Size = new Size(200, 150),
                                FillColor = Color.Transparent
                            };

                            var btnDownload = new Guna2Button
                            {
                                Text = "DOWNLOAD PROJECT",
                                Size = new Size(150, 45),
                                Location = new Point(0, 10),
                                Tag = reader["project_path"],
                                BorderRadius = 8,
                                FillColor = Color.FromArgb(67, 121, 223),
                                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                                ForeColor = Color.White,
                                Cursor = Cursors.Hand,
                                Animated = true
                            };
                            btnDownload.Click += DownloadProject_Click;

                            var btnUpload = new Guna2Button
                            {
                                Text = "UPLOAD WORK",
                                Size = new Size(150, 45),
                                Location = new Point(0, 65),
                                Tag = reader["id"],
                                BorderRadius = 8,
                                FillColor = Color.FromArgb(40, 167, 69),
                                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                                ForeColor = Color.White,
                                Cursor = Cursors.Hand,
                                Animated = true
                            };
                            btnUpload.Click += UploadCompleted_Click;

                            buttonPanel.Controls.Add(btnDownload);
                            buttonPanel.Controls.Add(btnUpload);

                            panel.Controls.Add(headerPanel);
                            panel.Controls.Add(detailsPanel);
                            panel.Controls.Add(buttonPanel);
                            flowLayoutPanel1.Controls.Add(panel);
                        }
                    }
                    else
                    {
                        var emptyLabel = new Guna2HtmlLabel
                        {
                            Text = "<div style='text-align: center; color: #6c757d; font-style: italic; margin: 30px;'>No ongoing projects found</div>",
                            AutoSize = false,
                            Size = new Size(700, 50)
                        };
                        flowLayoutPanel1.Controls.Add(emptyLabel);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading projects: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SocialLink_Click(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var linkLabel = sender as LinkLabel;
            var url = linkLabel?.Tag?.ToString();
            if (!string.IsNullOrEmpty(url))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to open link: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DownloadProject_Click(object sender, EventArgs e)
        {
            var btn = sender as Guna2Button;
            var relativePath = btn?.Tag?.ToString();

            if (string.IsNullOrEmpty(relativePath))
            {
                MessageBox.Show("No file available for download.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var fullPath = Path.GetFullPath(Path.Combine(Application.StartupPath, relativePath));
                if (!File.Exists(fullPath))
                {
                    MessageBox.Show("File not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (var sfd = new SaveFileDialog())
                {
                    sfd.FileName = Path.GetFileName(fullPath);
                    sfd.Filter = "All files (*.*)|*.*";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        File.Copy(fullPath, sfd.FileName, true);
                        MessageBox.Show("File downloaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Download failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UploadCompleted_Click(object sender, EventArgs e)
        {
            try
            {
                var btn = sender as Guna2Button;
                int projectId = Convert.ToInt32(btn?.Tag);
                using (var ofd = new OpenFileDialog())
                {
                    ofd.Title = "Select Completed Work";
                    ofd.Filter = "All Files|*.*";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        int freelancerId = new Proposal().GetFreelancerId(Program.name);
                        ProjectManager.CompleteProject(projectId, freelancerId, ofd.FileName);
                        MessageBox.Show("Project marked as completed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadProjects();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error completing project: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
