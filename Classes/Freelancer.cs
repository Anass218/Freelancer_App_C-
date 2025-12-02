using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Khin_Zaw_Oo_ADI.Classes
{
    internal class Freelancer : User
    {
        public string FacebookProfileLink { get; set; }
        public string InstagramProfileLink { get; set; }
        public string Skills { get; set; }
        public string Expertise { get; set; }
        public string PastWork { get; set; }
        public string PortfolioPath { get; set; }
        public string ProfilePath { get; set; }

        public override void SetupProfile()
        {
            using (var db = new DatabaseConnection())
            {
                if (db.OpenConnection())
                {
                    
                    string query = @"UPDATE freelancer 
                        SET facebook_profile_link = @fb,
                            instagram_profile_link = @ig,
                            skills = @skills,
                            expertise = @expertise,
                            pastwork = @pastwork,
                            portfolio = @portfolio,
                            upload_profile = @profile
                        WHERE username = @user";

                    using (var cmd = new MySqlCommand(query, db._connection))
                    {
                        cmd.Parameters.AddWithValue("@user", Username);
                        cmd.Parameters.AddWithValue("@fb", FacebookProfileLink);
                        cmd.Parameters.AddWithValue("@ig", InstagramProfileLink);
                        cmd.Parameters.AddWithValue("@skills", Skills);
                        cmd.Parameters.AddWithValue("@expertise", Expertise);
                        cmd.Parameters.AddWithValue("@pastwork", PastWork);
                        cmd.Parameters.AddWithValue("@portfolio", PortfolioPath);
                        cmd.Parameters.AddWithValue("@profile", ProfilePath);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            throw new Exception("No freelancer found with this username. Please complete initial registration first.");
                        }
                    }
                    db.CloseConnection();
                }
            }
        }
    }
}
