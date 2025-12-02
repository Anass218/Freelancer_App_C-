using Guna.UI2.WinForms;
using Khin_Zaw_Oo_ADI.Classes;
using MySql.Data.MySqlClient;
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
    public partial class AvailableProjects : UserControl
    {
        private FlowLayoutPanel flpProjects;
        private Guna2TextBox txtSearch;
        private ComboBox cmbCategory;
        private int freelancerId; // Store the logged-in freelancer's ID
        private DatabaseConnection _dbConnection;
        public AvailableProjects()
        {
            _dbConnection = new DatabaseConnection();
            freelancerId = GetFreelancerId(Program.name); // Get freelancer ID using DatabaseConnection
            if (freelancerId <= 0)
            {
                MessageBox.Show("Freelancer not found or invalid username.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            InitializeComponent();
            InitializeCustomComponents();
            LoadProjects();
            LoadCategories();
        }

        private void AvailableProjects_Load(object sender, EventArgs e)
        {

        }
        private void InitializeCustomComponents()
        {
            // Configure main container
            this.Size = new Size(955, 643);
            this.BackColor = Color.White;

            // Search Bar (TextBox)
            txtSearch = new Guna2TextBox
            {
                PlaceholderText = "Search projects by name...", 
                Size = new Size(300, 20),
                Location = new Point(20, 20),
                BackColor = Color.White,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 10),
                Margin = new Padding(0, 0, 10, 0)
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;
            txtSearch.Enter += (s, e) =>
            {
                if (txtSearch.Text == "Search projects by name...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }
            };
            txtSearch.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Search projects by name...";
                    txtSearch.ForeColor = Color.Gray;
                }
            };

            // Category Dropdown (ComboBox)
            cmbCategory = new ComboBox
            {
                Size = new Size(200, 20),
                Location = new Point(txtSearch.Right + 10, 20),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.System,
                Font = new Font("Segoe UI", 10)
            };
            cmbCategory.SelectedIndexChanged += CmbCategory_SelectedIndexChanged;

            // FlowLayoutPanel for projects
            flpProjects = new FlowLayoutPanel
            {
                Name = "flpProjects",
                AutoScroll = true,
                Size = new Size(935, 563), // Adjusted to fit below search and dropdown
                Location = new Point(10, 70),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle,
                WrapContents = false,
                FlowDirection = FlowDirection.TopDown,
                AutoScrollMargin = new Size(0, 20)
            };

            // Add controls to the UserControl
            this.Controls.Add(txtSearch);
            this.Controls.Add(cmbCategory);
            this.Controls.Add(flpProjects);
        }

        private void LoadCategories()
        {
            if (!_dbConnection.OpenConnection())
                return;

            try
            {
                string query = "SELECT DISTINCT project_category FROM projects WHERE project_category IS NOT NULL AND project_category != ''";
                cmbCategory.Items.Add("All Categories");
                using (var command = new MySqlCommand(query, _dbConnection._connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string category = reader["project_category"].ToString();
                        if (!string.IsNullOrEmpty(category) && !cmbCategory.Items.Contains(category))
                        {
                            cmbCategory.Items.Add(category);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dbConnection.CloseConnection();
            }
        }

        private void LoadProjects(string searchText = "", string category = "All Categories")
        {
            flpProjects.Controls.Clear();

            if (!_dbConnection.OpenConnection())
                return;

            try
            {

                string query = @"
                    SELECT p.id, p.project_name, p.project_description, p.project_deadline, p.project_budget, p.project_category 
                    FROM projects p 
                    WHERE p.project_deadline >= CURDATE()";
                if (!string.IsNullOrEmpty(searchText))
                {
                    query += " AND p.project_name LIKE @searchText";
                }
                if (category != "All Categories" && !string.IsNullOrEmpty(category))
                {
                    query += " AND p.project_category = @category ORDER BY p.id DESC";
                }

                using (var command = new MySqlCommand(query, _dbConnection._connection))
                {
                    command.Parameters.AddWithValue("@freelancerId", freelancerId);
                    if (!string.IsNullOrEmpty(searchText))
                    {
                        command.Parameters.AddWithValue("@searchText", $"%{searchText}%");
                    }
                    if (category != "All Categories" && !string.IsNullOrEmpty(category))
                    {
                        command.Parameters.AddWithValue("@category", category);
                    }

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var project = new
                            {
                                Id = reader.GetInt32("id"),
                                Name = reader["project_name"].ToString(),
                                Description = reader["project_description"].ToString(),
                                Deadline = reader.GetDateTime("project_deadline"),
                                Budget = reader.GetDouble("project_budget"),
                                Category = reader["project_category"].ToString()
                            };

                            var card = CreateProjectCard(project);
                            flpProjects.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading projects: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dbConnection.CloseConnection();
            }
        }

        private int GetFreelancerId(string username)
        {
            if (!_dbConnection.OpenConnection())
                return -1;

            try
            {
                string query = "SELECT id FROM freelancer WHERE username = @username";
                using (var command = new MySqlCommand(query, _dbConnection._connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    var result = command.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToInt32(result) : -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching freelancer ID: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
            finally
            {
                _dbConnection.CloseConnection();
            }
        }

        private Panel CreateProjectCard(dynamic project)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                Size = new Size(676, 190),
                Margin = new Padding(10, 10, 10, 15),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(15)
            };

            // Left Section (Project Info)
            var leftPanel = new Panel
            {
                Size = new Size(450, 180),
                Location = new Point(15, 15),
                BackColor = Color.Transparent
            };

            // Project Name
            var lblName = new Label
            {
                Text = TruncateText(project.Name, 35) ?? "Unnamed Project",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(430, 20),
                ForeColor = Color.FromArgb(64, 64, 64),
                Location = new Point(0, 0)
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

            // Project Details
            var lblDetails = new Label
            {
                Text = $"📅 {project.Deadline.ToString("dd MMM yyyy")} | " +
                      $"💰 ${project.Budget.ToString("0,0.00")}\n" +
                      $"📁 {TruncateText(project.Category, 25) ?? "Uncategorized"}",
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(0, 65),
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            leftPanel.Controls.Add(lblName);
            leftPanel.Controls.Add(lblDesc);
            leftPanel.Controls.Add(lblDetails);

            // Right Section (Buttons)
            var rightPanel = new Panel
            {
                Size = new Size(150, 90),
                Location = new Point(500, 15),
                BackColor = Color.Transparent
            };

            // Proposals Button
            var btnProposals = new Button
            {
                Text = "Bid On",
                Size = new Size(140, 30),
                Location = new Point(0, 35),
                BackColor = Color.Teal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnProposals.FlatAppearance.BorderColor = Color.Teal;
            btnProposals.FlatAppearance.BorderSize = 1;
            btnProposals.Click += (s, e) => ReviewProposals_Click(s, e, project.Id);

            // Status Indicator
            string statusText = (project.Deadline < DateTime.Today) ? "⚠️ Overdue" : "🟢 Active";
            Color statusColor = (project.Deadline < DateTime.Today) ? Color.OrangeRed : Color.LimeGreen;

            var statusLabel = new Label
            {
                Text = statusText,
                ForeColor = statusColor,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Location = new Point(0, 70),
                AutoSize = true
            };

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

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProjects(txtSearch.Text, cmbCategory.SelectedItem?.ToString());
        }

        private void CmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProjects(txtSearch.Text, cmbCategory.SelectedItem?.ToString());
        }

        private void ReviewProposals_Click(object sender, EventArgs e, int projectId)
        {
            if (projectId > 0)
            {
                var biddingForm = new BiddingSystem(projectId);
                biddingForm.ShowDialog(); // Use ShowDialog for modal behavior
            }
            else
            {
                MessageBox.Show("Invalid project ID for proposals.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
