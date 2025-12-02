using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Khin_Zaw_Oo_ADI.Classes
{
    internal class Client : User
    {
        // Properties to hold profile data
        public string FacebookProfileLink { get; set; }
        public string InstagramProfileLink { get; set; }
        public string UploadProfilePath { get; set; }

        // Override the abstract SetupProfile method from User class
        public override void SetupProfile()
        {
            // Validate inputs
            if (string.IsNullOrEmpty(Username) ||
                string.IsNullOrEmpty(FacebookProfileLink) ||
                string.IsNullOrEmpty(InstagramProfileLink) ||
                string.IsNullOrEmpty(UploadProfilePath))
            {
                throw new ArgumentException("All profile fields (Username, Facebook link, Instagram link, and profile picture path) must be provided.");
            }

            // Use DatabaseConnection to update the client profile
            using (var db = new DatabaseConnection())
            {
                if (db.OpenConnection())
                {
                    try
                    {
                        // SQL query to update the client profile
                        string query = "UPDATE client SET " +
                                       "facebook_profile_link = @facebook, " +
                                       "instagram_profile_link = @instagram, " +
                                       "upload_profile = @profile " +
                                       "WHERE username = @username";

                        using (var cmd = new MySqlCommand(query, db._connection))
                        {
                            // Add parameters to prevent SQL injection
                            cmd.Parameters.AddWithValue("@facebook", FacebookProfileLink);
                            cmd.Parameters.AddWithValue("@instagram", InstagramProfileLink);
                            cmd.Parameters.AddWithValue("@profile", UploadProfilePath);
                            cmd.Parameters.AddWithValue("@username", Username);

                            // Execute the query
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                throw new Exception("Profile update failed. No matching username found in the database.");
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        throw new Exception($"Database error: {ex.Message}", ex);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error setting up profile: {ex.Message}", ex);
                    }
                    finally
                    {
                        db.CloseConnection();
                    }
                }
                else
                {
                    throw new Exception("Failed to connect to the database.");
                }
            }
        }
        public int GetClientId(string username)
        {
            using (var db = new DatabaseConnection())
            {
                if (db.OpenConnection())
                {
                    try
                    {
                        string query = "SELECT id FROM client WHERE username = @username";
                        using (var cmd = new MySqlCommand(query, db._connection))
                        {
                            cmd.Parameters.AddWithValue("@username", username);
                            var result = cmd.ExecuteScalar();
                            if (result != null)
                            {
                                return Convert.ToInt32(result);
                            }
                            else
                            {
                                throw new Exception("Client not found.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error getting client ID: {ex.Message}", ex);
                    }
                    finally
                    {
                        db.CloseConnection();
                    }
                }
                else
                {
                    throw new Exception("Failed to connect to the database.");
                }
            }
        }
    }
}
