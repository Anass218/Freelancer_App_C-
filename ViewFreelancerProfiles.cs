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
    public partial class ViewFreelancerProfiles : UserControl
    {
        public ViewFreelancerProfiles()
        {
            InitializeComponent();
            LoadFreelancers();
        }

        private void ViewFreelancerProfiles_Load(object sender, EventArgs e)
        {
            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
        }
        private void LoadFreelancers(string searchTerm = "")
        {
            try
            {
                flowLayoutPanel1.Controls.Clear(); // Clear existing cards

                using (var db = new DatabaseConnection())
                {
                    if (db.OpenConnection())
                    {
                        string query = @"SELECT username, skills, expertise, pastwork, portfolio, upload_profile 
                               FROM freelancer 
                               WHERE username LIKE @search";

                        using (var cmd = new MySqlCommand(query, db._connection))
                        {
                            cmd.Parameters.AddWithValue("@search", $"%{searchTerm}%");

                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    var freelancer = new
                                    {
                                        Username = reader["username"].ToString(),
                                        Skills = reader["skills"].ToString(),
                                        Expertise = reader["expertise"].ToString(),
                                        PastWork = reader["pastwork"].ToString(),
                                        Portfolio = reader["portfolio"].ToString(),
                                        ProfileImage = reader["upload_profile"].ToString()
                                    };
                                    CreateFreelancerCard(freelancer);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading freelancers: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateFreelancerCard(dynamic freelancer)
        {
            // Main card container
            var card = new Guna2Panel
            {
                Size = new Size(250, 300),
                Margin = new Padding(40),
                BorderRadius = 15,
                FillColor = Color.White,
                BorderColor = Color.FromArgb(229, 229, 229),
                BorderThickness = 1
            };

            // Profile picture
            var imgProfile = new Guna2CirclePictureBox
            {
                Size = new Size(150, 150),
                Location = new Point(50, 20),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = File.Exists(freelancer.ProfileImage) ?
                      Image.FromFile(freelancer.ProfileImage) :
                       Image.FromFile(@"..\..\default.jpg")

            };

            // Name label
            var lblName = new Guna2HtmlLabel
            {
                Location = new Point(20, 180),
                AutoSize = false,
                Size = new Size(210, 30),
                Text = $"<b>{freelancer.Username}</b>",
                TextAlignment = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            // View Details button
            var btnDetails = new Guna2Button
            {
                Text = "View Details",
                Location = new Point(20, 220),
                Size = new Size(100, 35),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FillColor = Color.FromArgb(100, 149, 237),
                ForeColor = Color.White
            };
            btnDetails.Click += (s, e) => ShowFreelancerDetails(freelancer);

            // View Portfolio button
            var btnPortfolio = new Guna2Button
            {
                Text = "Portfolio",
                Location = new Point(130, 220),
                Size = new Size(100, 35),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FillColor = Color.FromArgb(60, 179, 113),
                ForeColor = Color.White
            };
            btnPortfolio.Click += (s, e) => OpenPortfolio(freelancer.Portfolio);

            // Add hover animation
            card.MouseEnter += (s, e) => card.ShadowDecoration.Enabled = true;
            card.MouseLeave += (s, e) => card.ShadowDecoration.Enabled = false;

            // Add controls to card
            card.Controls.Add(imgProfile);
            card.Controls.Add(lblName);
            card.Controls.Add(btnDetails);
            card.Controls.Add(btnPortfolio);

            // Add card to flow layout
            flowLayoutPanel1.Controls.Add(card);
        }

        private void ShowFreelancerDetails(dynamic freelancer)
        {
            using (var detailForm = new Form())
            {
                detailForm.Size = new Size(400, 500);
                detailForm.StartPosition = FormStartPosition.CenterScreen;
                detailForm.FormBorderStyle = FormBorderStyle.FixedDialog;

                var panel = new Guna2Panel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(20),
                    BorderRadius = 15,
                    FillColor = Color.White
                };

                var imgProfile = new Guna2CirclePictureBox
                {
                    Size = new Size(150, 150),
                    Location = new Point(125, 20),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Image = File.Exists(freelancer.ProfileImage) ?
                          Image.FromFile(freelancer.ProfileImage) :
                          Image.FromFile(@"..\..\default.jpg")
                };

                var lblName = new Label
                {
                    Text = freelancer.Username,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(20, 190)
                };

                var lblSkills = new Label
                {
                    Text = $"Skills: {freelancer.Skills}",
                    Location = new Point(20, 230),
                    AutoSize = true,
                    MaximumSize = new Size(360, 0)
                };

                var lblExpertise = new Label
                {
                    Text = $"Expertise: {freelancer.Expertise}",
                    Location = new Point(20, 260),
                    AutoSize = true,
                    MaximumSize = new Size(360, 0)
                };

                var lblExperience = new Label
                {
                    Text = $"Experience: {freelancer.PastWork}",
                    Location = new Point(20, 290),
                    AutoSize = true,
                    MaximumSize = new Size(360, 0)
                };

                panel.Controls.Add(imgProfile);
                panel.Controls.Add(lblName);
                panel.Controls.Add(lblSkills);
                panel.Controls.Add(lblExpertise);
                panel.Controls.Add(lblExperience);

                detailForm.Controls.Add(panel);
                detailForm.ShowDialog();
            }
        }

        private void OpenPortfolio(string portfolioPath)
        {
            try
            {
                string fullPath = Path.GetFullPath(portfolioPath);
                if (File.Exists(fullPath))
                {
                    System.Diagnostics.Process.Start(fullPath);
                }
                else
                {
                    MessageBox.Show("Portfolio file not found!", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening portfolio: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void search_box_TextChanged(object sender, EventArgs e)
        {
            // Add slight delay to prevent rapid searching
            Timer searchTimer = new Timer { Interval = 300 };
            searchTimer.Tick += (s, ev) =>
            {
                LoadFreelancers(search_box.Text.Trim());
                searchTimer.Stop();
                searchTimer.Dispose();
            };
            searchTimer.Start();
        }
    }
}
