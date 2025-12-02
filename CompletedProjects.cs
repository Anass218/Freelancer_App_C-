using Guna.UI2.WinForms;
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
    public partial class CompletedProjects : UserControl
    {
        public CompletedProjects()
        {
            InitializeComponent();
            LoadCompletedProjects();
        }

        private void CompletedProjects_Load(object sender, EventArgs e)
        {

        }
        private void LoadCompletedProjects()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();
                int freelancerId = new Proposal().GetFreelancerId(Program.name);

                using (var reader = ProjectManager.GetCompletedProjects(freelancerId))
                {
                    if (reader != null && reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            var panel = new Guna2Panel
                            {
                                Size = new Size(650, 250),
                                Margin = new Padding(20),
                                BorderRadius = 15,
                                FillColor = Color.White,
                                Padding = new Padding(20)
                            };

                            // Project Details
                            var lblProject = new Guna2HtmlLabel
                            {
                                Text = $"<b>{reader["project_name"]}</b>",
                                Location = new Point(100, 20),
                                AutoSize = true,
                                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                                ForeColor = Color.FromArgb(64, 64, 64)
                            };

                            var lblClient = new Guna2HtmlLabel
                            {
                                Text = $"Client: {reader["client_name"]}",
                                Location = new Point(100, 50),
                                AutoSize = true,
                                Font = new Font("Segoe UI", 9),
                                ForeColor = SystemColors.ControlDarkDark
                            };

                            // Rating Control
                            var ratingStars = new Guna2RatingStar
                            {
                                Location = new Point(100, 80),
                                Value = reader["rating"] is DBNull ? 0 : Convert.ToSingle(reader["rating"]),
                                ReadOnly = true,
                                FillColor = Color.LightGray,
                                RatingColor = Color.Purple,
                                Size = new Size(150, 28)
                            };

                            var lblRatingText = new Guna2HtmlLabel
                            {
                                Text = reader["rating"] is DBNull ? "(Not Rated)" : $"{ratingStars.Value:0.0}/5",
                                Location = new Point(260, 85),
                                AutoSize = true,
                                Font = new Font("Segoe UI", 9),
                                ForeColor = SystemColors.ControlDarkDark
                            };

                            // Review Box
                            var txtReview = new Guna2TextBox
                            {
                                Text = reader["review"] is DBNull ? "No review provided" : reader["review"].ToString(),
                                PlaceholderText= "No review provided",
                                PlaceholderForeColor=Color.DimGray,
                                Location = new Point(100, 115),
                                Size = new Size(500, 100),
                                ReadOnly = true,
                                Multiline = true,
                                BorderThickness = 0,
                                FillColor = Color.FromArgb(245, 245, 245),
                                Font = new Font("Segoe UI", 9),
                                ForeColor = Color.FromArgb(64, 64, 64),
                                Margin = new Padding(0, 10, 0, 0)
                            };

                            // Download Button
                            var btnDownload = new Guna2Button
                            {
                                Text = "Download",
                                Location = new Point(500, 20),  // Top-right corner
                                Size = new Size(100, 30),
                                BorderRadius = 10,
                                FillColor = Color.DodgerBlue,
                                ForeColor = Color.White
                            };

                            string filePath = reader["completed_project_path"].ToString();
                            btnDownload.Click += (sender, e) => DownloadFile(filePath);

                            // Add controls to panel
                            panel.Controls.Add(lblProject);
                            panel.Controls.Add(lblClient);
                            panel.Controls.Add(ratingStars);
                            panel.Controls.Add(lblRatingText);
                            panel.Controls.Add(txtReview);
                            panel.Controls.Add(btnDownload);  // Add download button

                            flowLayoutPanel1.Controls.Add(panel);
                        }
                    }
                    else
                    {
                        var lblNoProjects = new Guna2HtmlLabel
                        {
                            Text = "<i>No completed projects found</i>",
                            AutoSize = true,
                            ForeColor = Color.Black,
                            Font = new Font("Segoe UI", 12),
                            Margin = new Padding(20)
                        };
                        flowLayoutPanel1.Controls.Add(lblNoProjects);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading completed projects: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DownloadFile(string relativePath)
        {
            try
            {
                // Convert relative path to absolute path
                string fullPath = Path.GetFullPath(Path.Combine(Application.StartupPath, relativePath));

                if (File.Exists(fullPath))
                {
                    using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                    {
                        saveFileDialog.FileName = Path.GetFileName(fullPath);
                        saveFileDialog.Filter = "All Files|*.*";

                        if (saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            File.Copy(fullPath, saveFileDialog.FileName, true);
                            MessageBox.Show("File downloaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("File not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error downloading file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
