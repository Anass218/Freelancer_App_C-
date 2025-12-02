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
    public partial class ViewMyProjects : UserControl
    {
        private FlowLayoutPanel flpProjects;
        public ViewMyProjects()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadProjects();
        }

        private void ViewMyProjects_Load(object sender, EventArgs e)
        {

        }
        private void InitializeCustomComponents()
        {
            // Configure main container
            this.Size = new Size(955, 643);
            this.BackColor = Color.White;

            // Initialize FlowLayoutPanel
            flpProjects = new FlowLayoutPanel
            {
                Name = "flpProjects",
                AutoScroll = true,
                Size = new Size(935, 623),
                Location = new Point(10, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.WhiteSmoke,
                WrapContents = false,
                FlowDirection = FlowDirection.TopDown,
                AutoScrollMargin = new Size(0, 20)
            };

            this.Controls.Add(flpProjects);
        }

        private void LoadProjects()
        {
            flpProjects.Controls.Clear();

            try
            {
                // Check if Program.name is valid
                if (string.IsNullOrEmpty(Program.name))
                {
                    throw new Exception("Client name is not set or is invalid.");
                }

                int clientId = new Project().GetClientId(Program.name);
                if (clientId <= 0)
                {
                    throw new Exception("Invalid client ID retrieved.");
                }

                var projects = Project.GetProjectsByClientId(clientId);

                if (projects == null || projects.Count == 0)
                {
                    var lbl = new Label
                    {
                        Text = "🌟 No projects found. Start by creating a new project!",
                        AutoSize = true,
                        ForeColor = Color.Gray,
                        Font = new Font("Segoe UI", 12),
                        Margin = new Padding(20)
                    };
                    flpProjects.Controls.Add(lbl);
                    return;
                }

                foreach (var project in projects)
                {
                    if (project == null) continue; // Skip null projects
                    var card = CreateProjectCard(project);
                    flpProjects.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading projects: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateProjectCard(Project project)
        {
            if (project == null)
            {
                return new Panel(); // Return empty panel to avoid null reference
            }

            var card = new Panel
            {
                BackColor = Color.White,
                Size = new Size(676, 190),
                Margin = new Padding(10, 10, 10, 15),
                Padding = new Padding(15),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Left Section (Project Info)
            var leftPanel = new Panel
            {
                Size = new Size(450, 180),
                Location = new Point(15, 15)
            };

            // Project Name
            var lblName = new Label
            {
                Text = TruncateText(project.Name, 35) ?? "Unnamed Project",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(430, 20),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            // Project Description
            var lblDesc = new Label
            {
                Text = TruncateText(project.Description, 1000) ?? "No description provided",
                Font = new Font("Segoe UI", 9),
                Location = new Point(0, 25),
                Size = new Size(430, 40),
                ForeColor = Color.Gray
            };

            // Project Details (formatted to match the screenshot)
            var lblDetails = new Label
            {
                Text = $"📅 {project.Deadline.ToString("dd MMM yyyy")} | " +
                      $"💰 {project.Budget.ToString("0,0.00")}\n" +
                      $"📁 {TruncateText(project.Category, 25) ?? "Uncategorized"}",
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(0, 65),
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            leftPanel.Controls.Add(lblName);
            leftPanel.Controls.Add(lblDesc);
            leftPanel.Controls.Add(lblDetails);

            // Right Section (Buttons & Status)
            var rightPanel = new Panel
            {
                Size = new Size(150, 90),
                Location = new Point(500, 15)
            };

            // Download Button
            var btnDownload = new Button
            {
                Text = "Download",
                Size = new Size(140, 30),
                Location = new Point(0, 0),
                Tag = project.FilePath ?? string.Empty, // Default to empty if null
                BackColor = Color.Transparent,
                ForeColor = Color.SteelBlue,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDownload.FlatAppearance.BorderColor = Color.SteelBlue;
            btnDownload.FlatAppearance.BorderSize = 1;
            btnDownload.Click += DownloadFile_Click;

            // Proposals Button
            var btnProposals = new Button
            {
                Text = "Proposals",
                Size = new Size(140, 30),
                Location = new Point(0, 35),
                Tag = project.Id > 0 ? project.Id : 0, // Ensure valid ID
                BackColor = Color.Transparent,
                ForeColor = Color.Teal,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnProposals.FlatAppearance.BorderColor = Color.Teal;
            btnProposals.FlatAppearance.BorderSize = 1;
            btnProposals.Click += ReviewProposals_Click;

            // Status Indicator
            string statusText = (project.Deadline < DateTime.Today) ? "⚠️ Overdue" : "🟢 Active";
            Color statusColor = (project.Deadline < DateTime.Today) ? Color.OrangeRed : Color.LimeGreen;

            var statusLabel = new Label
            {
                Text = statusText,
                ForeColor = statusColor,
                AutoSize = true,
                Location = new Point(0, 70),
                Font = new Font("Segoe UI", 8, FontStyle.Bold)
            };

            rightPanel.Controls.Add(btnDownload);
            rightPanel.Controls.Add(btnProposals);
            rightPanel.Controls.Add(statusLabel);

            card.Controls.Add(leftPanel);
            card.Controls.Add(rightPanel);

            return card;
        }

        private string TruncateText(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text))
                return null;

            if (text.Length <= maxLength)
                return text;

            return text.Substring(0, maxLength) + "...";
        }

        private void DownloadFile_Click(object sender, EventArgs e)
        {
            var filePath = (sender as Button)?.Tag as string;
            if (string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show("No file available for download.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var fullPath = Path.GetFullPath(Path.Combine(Application.StartupPath, filePath));
                if (!File.Exists(fullPath))
                {
                    MessageBox.Show("File not found in the project repository!", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (var sfd = new SaveFileDialog())
                {
                    sfd.FileName = Path.GetFileName(fullPath);
                    sfd.Filter = "All files (*.*)|*.*";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        File.Copy(fullPath, sfd.FileName, true);
                        MessageBox.Show("File downloaded successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Download failed: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReviewProposals_Click(object sender, EventArgs e)
        {
            if ((sender as Button)?.Tag is int projectId && projectId > 0)
            {
                var biddingForm = new BiddingSystem(projectId);
                biddingForm.Show();
            }
            else
            {
                MessageBox.Show("Invalid project ID for proposals.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void RefreshProjects()
        {
            LoadProjects();
        }
    }
}
