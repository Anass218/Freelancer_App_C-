using Guna.UI2.WinForms;
using Khin_Zaw_Oo_ADI.Classes;
using MySql.Data.MySqlClient;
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
    public partial class ReviewRating : UserControl
    {
        public ReviewRating()
        {
            InitializeComponent();
            LoadCompletedProjects();
        }

        private void ReviewRating_Load(object sender, EventArgs e)
        {

        }
        private void LoadCompletedProjects()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();
                int clientId = new Client().GetClientId(Program.name);

                using (var reader = ProjectManager.GetCompletedProjectsForClient(clientId))
                {
                    if (reader != null && reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            var panel = new Guna2Panel
                            {
                                Size = new Size(650, 300),
                                Margin = new Padding(20),
                                BorderRadius = 15,
                                FillColor = Color.White,
                                Padding = new Padding(20)
                            };

                            // Project Details
                            var lblProject = new Guna2HtmlLabel
                            {
                                Text = $"<b>{reader["project_name"]}</b>",
                                Location = new Point(20, 20),
                                AutoSize = true,
                                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                                ForeColor = Color.FromArgb(64, 64, 64)
                            };

                            var lblFreelancer = new Guna2HtmlLabel
                            {
                                Text = $"Freelancer: {reader["freelancer_name"]}",
                                Location = new Point(20, 50),
                                AutoSize = true,
                                Font = new Font("Segoe UI", 9),
                                ForeColor = SystemColors.ControlDarkDark
                            };

                            // Rating Control
                            var ratingStars = new Guna2RatingStar
                            {
                                Location = new Point(20, 80),
                                Value = reader["rating"] is DBNull ? 0 : Convert.ToSingle(reader["rating"]),
                                FillColor = Color.LightGray,
                                RatingColor = Color.Purple,
                                Size = new Size(150, 28)
                            };

                            // Review Box
                            var txtReview = new Guna2TextBox
                            {
                                Text = reader["review"] is DBNull ? "" : reader["review"].ToString(),
                                PlaceholderText = "Write a review...",
                                Location = new Point(20, 115),
                                Size = new Size(500, 100),
                                Multiline = true,
                                BorderThickness = 1,
                                FillColor = Color.FromArgb(245, 245, 245),
                                Font = new Font("Segoe UI", 9),
                                ForeColor = Color.FromArgb(64, 64, 64),
                                Margin = new Padding(0, 10, 0, 0)
                            };

                            // Submit Button
                            var btnSubmit = new Guna2Button
                            {
                                Text = "Submit Review",
                                Location = new Point(530, 115),
                                Size = new Size(100, 25),
                                BorderRadius = 10,
                                FillColor = Color.Green,
                                ForeColor = Color.White,
                                Tag = reader["id"]
                            };
                            btnSubmit.Click += (s, e) => SubmitReview(Convert.ToInt32(btnSubmit.Tag), txtReview.Text, ratingStars.Value);

                            // Download Button
                            var btnDownload = new Guna2Button
                            {
                                Text = "Download",
                                Location = new Point(530, 20),
                                Size = new Size(100, 25),
                                BorderRadius = 10,
                                FillColor = Color.DodgerBlue,
                                ForeColor = Color.White,
                                Tag = reader["completed_project_path"]
                            };
                            btnDownload.Click += (s, e) => DownloadFile(btnDownload.Tag.ToString());

                            // Add controls to panel
                            panel.Controls.Add(lblProject);
                            panel.Controls.Add(lblFreelancer);
                            panel.Controls.Add(ratingStars);
                            panel.Controls.Add(txtReview);
                            panel.Controls.Add(btnSubmit);
                            panel.Controls.Add(btnDownload);

                            flowLayoutPanel1.Controls.Add(panel);
                        }
                    }
                    else
                    {
                        var lblNoProjects = new Guna2HtmlLabel
                        {
                            Text = "<i>No completed projects found</i>",
                            AutoSize = true,
                            ForeColor = SystemColors.ControlDark,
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

        private void SubmitReview(int projectId, string review, float rating)
        {
            try
            {
                using (var db = new DatabaseConnection())
                {
                    if (db.OpenConnection())
                    {
                        string query = "UPDATE completed_projects SET review = @review, rating = @rating WHERE id = @projectId";
                        using (var cmd = new MySqlCommand(query, db._connection))
                        {
                            cmd.Parameters.AddWithValue("@review", review);
                            cmd.Parameters.AddWithValue("@rating", rating);
                            cmd.Parameters.AddWithValue("@projectId", projectId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                MessageBox.Show("Review submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCompletedProjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting review: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
