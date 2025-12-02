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
    public partial class FreelancerDashboard : Form
    {
        public FreelancerDashboard()
        {
            InitializeComponent();
        }

        private void logout_button_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Do you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void FreelancerDashboard_Load(object sender, EventArgs e)
        {
            lblUsername.Text = Program.name;
            LoadProfilePicture(); // Load existing profile picture on dashboard load
        }

        private void profile_setup_button_Click(object sender, EventArgs e)
        {
            var user_control = new ProfileSetUpForFreelancer { Dock = DockStyle.Fill };
            user_control.ProfilePictureUploaded += UserControl_ProfilePictureUploaded; // Subscribe to event
            screen_panel.Controls.Add(user_control);
            screen_panel.Visible = true;
            user_control.BringToFront();
        }
        // Load profile picture from database
        private void LoadProfilePicture()
        {
            using (var db = new DatabaseConnection())
            {
                if (db.OpenConnection())
                {
                    try
                    {
                        string query = "SELECT upload_profile FROM freelancer WHERE username = @username";
                        using (var cmd = new MySqlCommand(query, db._connection))
                        {
                            cmd.Parameters.AddWithValue("@username", Program.name);
                            var result = cmd.ExecuteScalar();

                            if (result != null && result != DBNull.Value)
                            {
                                string profilePath = result.ToString();
                                if (File.Exists(profilePath))
                                {
                                    profile_image.Image = Image.FromFile(profilePath);
                                    profile_image.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading profile picture: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        db.CloseConnection();
                    }
                }
            }
        }

        // Event handler for when profile picture is uploaded
        private void UserControl_ProfilePictureUploaded(object sender, string profilePath)
        {
            if (File.Exists(profilePath))
            {
                profile_image.Image = Image.FromFile(profilePath); // Update existing PictureBox
                profile_image.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void button_available_projects_Click(object sender, EventArgs e)
        {
            if(is_profile_complete())
            {
                var user_control = new AvailableProjects { Dock = DockStyle.Fill };
                screen_panel.Controls.Add(user_control);
                screen_panel.Visible = true;
                user_control.BringToFront();
            }
            else
            {
                MessageBox.Show("Please complete your profile first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private bool is_profile_complete()
        {
            DatabaseConnection conn = new DatabaseConnection();
            string query = "select count(*) from freelancer where username=@username and facebook_profile_link is not null and instagram_profile_link is not null and upload_profile is not null";

            if (conn.OpenConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn._connection);
                cmd.Parameters.AddWithValue("@username", Program.name);
                int profileCount = Convert.ToInt32(cmd.ExecuteScalar());
                conn.CloseConnection();

                return profileCount > 0;
            }

            return false;
        }

        private void button_ongoing_projects_Click(object sender, EventArgs e)
        {
            if (is_profile_complete())
            {
                var user_control = new OngoingProjects { Dock = DockStyle.Fill };
                screen_panel.Controls.Add(user_control);
                screen_panel.Visible = true;
                user_control.BringToFront();
            }
            else
            {
                MessageBox.Show("Please complete your profile first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button_completed_projects_Click(object sender, EventArgs e)
        {
            if (is_profile_complete())
            {
                var user_control = new CompletedProjects { Dock = DockStyle.Fill };
                screen_panel.Controls.Add(user_control);
                screen_panel.Visible = true;
                user_control.BringToFront();
            }
            else
            {
                MessageBox.Show("Please complete your profile first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
