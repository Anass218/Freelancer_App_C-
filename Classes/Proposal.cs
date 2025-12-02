using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Khin_Zaw_Oo_ADI.Classes
{
    internal class Proposal
    {
        public int Id { get; set; }
        public int FreelancerId { get; set; }
        public int ProjectId { get; set; }
        public string ProposalPath { get; set; }
        public string BidStatus { get; set; } = "pending";
        public string FreelancerName { get; set; }
        public string Skills { get; set; }
        public string Expertise { get; set; }
        public string Portfolio { get; set; }
        public string Facebook { get; set; }
        public string Instagram { get; set; }

        private readonly DatabaseConnection _db = new DatabaseConnection();

        public void Save()
        {
            Validate();

            using (_db)
            {
                if (_db.OpenConnection())
                {
                    const string query = @"INSERT INTO proposals 
                        (freelancer_id, project_id, proposal_path, bid_status)
                        VALUES (@fid, @pid, @path, @status)";

                    using (var cmd = new MySqlCommand(query, _db._connection))
                    {
                        cmd.Parameters.AddWithValue("@fid", FreelancerId);
                        cmd.Parameters.AddWithValue("@pid", ProjectId);
                        cmd.Parameters.AddWithValue("@path", ProposalPath);
                        cmd.Parameters.AddWithValue("@status", BidStatus);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public void UpdateStatus(string newStatus)
        {
            if (!new List<string> { "hired", "rejected", "pending" }.Contains(newStatus.ToLower()))
                throw new ArgumentException("Invalid status");

            using (var db = new DatabaseConnection())
            {
                if (db.OpenConnection())
                {
                    const string query = @"UPDATE proposals 
                                         SET bid_status = @status 
                                         WHERE id = @id";
                    using (var cmd = new MySqlCommand(query, db._connection))
                    {
                        cmd.Parameters.AddWithValue("@status", newStatus);
                        cmd.Parameters.AddWithValue("@id", Id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void Validate()
        {
            if (FreelancerId <= 0) throw new ArgumentException("Invalid freelancer ID");
            if (ProjectId <= 0) throw new ArgumentException("Invalid project ID");
            if (string.IsNullOrWhiteSpace(ProposalPath))
                throw new ArgumentException("Proposal file path is required");
        }

        public static List<Proposal> GetProposalsByProjectId(int projectId)
        {
            var proposals = new List<Proposal>();
            using (var db = new DatabaseConnection())
            {
                if (db.OpenConnection())
                {
                    const string query = @"SELECT p.id, p.proposal_path, p.bid_status,
                                         f.username AS freelancer_name, f.skills, f.expertise,
                                         f.portfolio, f.facebook_profile_link, f.instagram_profile_link
                                         FROM proposals p
                                         JOIN freelancer f ON p.freelancer_id = f.id
                                         WHERE p.project_id = @pid";

                    using (var cmd = new MySqlCommand(query, db._connection))
                    {
                        cmd.Parameters.AddWithValue("@pid", projectId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                proposals.Add(new Proposal
                                {
                                    Id = reader.GetInt32("id"),
                                    ProposalPath = reader.GetString("proposal_path"),
                                    BidStatus = reader.GetString("bid_status"),
                                    FreelancerName = reader.GetString("freelancer_name"),
                                    Skills = reader.GetString("skills"),
                                    Expertise = reader.GetString("expertise"),
                                    Portfolio = reader.GetString("portfolio"),
                                    Facebook = reader.GetString("facebook_profile_link"),
                                    Instagram = reader.GetString("instagram_profile_link")
                                });
                            }
                        }
                    }
                }
            }
            return proposals;
        }
        public int GetFreelancerId(string username)
        {
            using (var db = new DatabaseConnection())
            {
                if (db.OpenConnection())
                {
                    using (var cmd = new MySqlCommand("SELECT id FROM freelancer WHERE username = @user", db._connection))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                throw new Exception("Database connection failed");
            }
        }

        public static Proposal GetFreelancerProposal(int projectId, int freelancerId)
        {
            using (var db = new DatabaseConnection())
            {
                if (db.OpenConnection())
                {
                    const string query = @"SELECT * FROM proposals 
                                         WHERE project_id = @pid 
                                         AND freelancer_id = @fid";
                    using (var cmd = new MySqlCommand(query, db._connection))
                    {
                        cmd.Parameters.AddWithValue("@pid", projectId);
                        cmd.Parameters.AddWithValue("@fid", freelancerId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Proposal
                                {
                                    Id = reader.GetInt32("id"),
                                    BidStatus = reader.GetString("bid_status"),
                                    ProposalPath = reader.GetString("proposal_path")
                                };
                            }
                        }
                    }
                }
            }
            return null;
        }
    }
}

