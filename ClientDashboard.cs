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
    public partial class ClientDashboard : Form
    {
        public ClientDashboard()
        {
            InitializeComponent();
        }

        private void ClientDashboard_Load(object sender, EventArgs e)
        {
            lblUsername.Text=Program.name;
            LoadProfilePicture();
        }

        private void profile_setup_button_Click(object sender, EventArgs e)
        {
            var user_control = new ProfileSetUpForClient { Dock = DockStyle.Fill };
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
                        string query = "SELECT upload_profile FROM client WHERE username = @username";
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
                                    profile_image.SizeMode = PictureBoxSizeMode.StretchImage; // Ensure stretch mode
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading profile picture: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                profile_image.SizeMode = PictureBoxSizeMode.StretchImage; // Ensure stretch mode
            }
        }

        private void button_logout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Do you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void button_freelancer_profiles_Click(object sender, EventArgs e)
        {
            if (is_profile_complete())
            {
                var user_control = new ViewFreelancerProfiles { Dock = DockStyle.Fill };
                screen_panel.Controls.Add(user_control);
                screen_panel.Visible = true;
                user_control.BringToFront();
            }
            else
            {
                MessageBox.Show("Please complete your profile first!", "Profile Incomplete!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private bool is_profile_complete()
        {
            DatabaseConnection conn = new DatabaseConnection();
            string query = "select count(*) from client where username=@username and facebook_profile_link is not null and instagram_profile_link is not null and upload_profile is not null";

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

        private void button_post_new_project_Click(object sender, EventArgs e)
        {
            if (is_profile_complete())
            {
                var user_control = new Post_New_Project { Dock = DockStyle.Fill };
                screen_panel.Controls.Add(user_control);
                screen_panel.Visible = true;
                user_control.BringToFront();
            }
            else
            {
                MessageBox.Show("Please complete your profile first!", "Profile Incomplete!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button_view_my_projects_Click(object sender, EventArgs e)
        {
            if (is_profile_complete())
            {
                var user_control = new ViewMyProjects { Dock = DockStyle.Fill };
                screen_panel.Controls.Add(user_control);
                screen_panel.Visible = true;
                user_control.BringToFront();
            }
            else
            {
                MessageBox.Show("Please complete your profile first!", "Profile Incomplete!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button_review_and_ratings_Click(object sender, EventArgs e)
        {
            if (is_profile_complete())
            {
                var user_control = new ReviewRating { Dock = DockStyle.Fill };
                screen_panel.Controls.Add(user_control);
                screen_panel.Visible = true;
                user_control.BringToFront();
            }
            else
            {
                MessageBox.Show("Please complete your profile first!", "Profile Incomplete!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
