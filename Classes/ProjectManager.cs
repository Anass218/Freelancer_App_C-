using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Khin_Zaw_Oo_ADI.Classes
{
    internal class ProjectManager
    {
        public static void CompleteProject(int projectId, int freelancerId, string completedFilePath)
        {
            try
            {
                string newPath = MoveFileToCompleted(completedFilePath);

                using (var db = new DatabaseConnection())
                {
                    if (db.OpenConnection())
                    {
                        // Insert into completed projects
                        const string query = @"INSERT INTO completed_projects 
                            (completed_project_path, freelancer_id, project_id, client_id)
                            VALUES (@path, @fid, @pid, 
                            (SELECT clientid FROM projects WHERE id = @pid))";

                        using (var cmd = new MySqlCommand(query, db._connection))
                        {
                            cmd.Parameters.AddWithValue("@path", newPath);
                            cmd.Parameters.AddWithValue("@fid", freelancerId);
                            cmd.Parameters.AddWithValue("@pid", projectId);
                            cmd.ExecuteNonQuery();
                        }

                        // Update proposal status
                        const string updateQuery = @"UPDATE proposals 
                            SET bid_status = 'completed' 
                            WHERE project_id = @pid AND freelancer_id = @fid";

                        using (var updateCmd = new MySqlCommand(updateQuery, db._connection))
                        {
                            updateCmd.Parameters.AddWithValue("@pid", projectId);
                            updateCmd.Parameters.AddWithValue("@fid", freelancerId);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"CompleteProject failed: {ex.Message}");
            }
        }

        private static string MoveFileToCompleted(string sourcePath)
        {
            try
            {
                
                string relativeDir = @"..\..\Completed_Projects";
                string fullDir = Path.GetFullPath(Path.Combine(Application.StartupPath, relativeDir));
                Directory.CreateDirectory(fullDir);

                string fileName = Path.GetFileName(sourcePath);
                string destPath = Path.Combine(fullDir, fileName);

                // Handle existing files
                if (File.Exists(destPath))
                {
                    string guid = Guid.NewGuid().ToString().Substring(0, 8);
                    destPath = Path.Combine(fullDir, $"{guid}_{fileName}");
                }

                File.Copy(sourcePath, destPath);

                // Return relative path for database storage
                return Path.Combine(relativeDir, Path.GetFileName(destPath));
            }
            catch (Exception ex)
            {
                throw new Exception($"File move failed: {ex.Message}");
            }
        }

        public static MySqlDataReader GetOngoingProjects(int freelancerId)
        {
            var db = new DatabaseConnection();
            if (db.OpenConnection())
            {
                const string query = @"SELECT 
                    p.id, p.project_name, p.project_description, 
                    p.project_deadline, p.project_budget, p.project_path,
                    c.username AS client_name, 
                    c.facebook_profile_link, c.instagram_profile_link
                    FROM projects p
                    JOIN proposals pr ON p.id = pr.project_id
                    JOIN client c ON p.clientid = c.id
                    WHERE pr.freelancer_id = @fid 
                    AND pr.bid_status = 'hired'";

                var cmd = new MySqlCommand(query, db._connection);
                cmd.Parameters.AddWithValue("@fid", freelancerId);
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            return null;
        }

        public static MySqlDataReader GetCompletedProjects(int freelancerId)
        {
            var db = new DatabaseConnection();
            if (db.OpenConnection())
            {
                const string query = @"SELECT 
            cp.id, 
            cp.completed_project_path, 
            COALESCE(cp.review, '') AS review,
            COALESCE(cp.rating, 0) AS rating,
            p.project_name, 
            c.username AS client_name
            FROM completed_projects cp
            JOIN projects p ON cp.project_id = p.id
            JOIN client c ON cp.client_id = c.id
            WHERE cp.freelancer_id = @fid";

                var cmd = new MySqlCommand(query, db._connection);
                cmd.Parameters.AddWithValue("@fid", freelancerId);
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            return null;
        }
        public static MySqlDataReader GetCompletedProjectsForClient(int clientId)
        {
            var db = new DatabaseConnection();
            if (db.OpenConnection())
            {
                const string query = @"SELECT 
            cp.id, 
            cp.completed_project_path, 
            COALESCE(cp.review, 'No review') AS review,
            COALESCE(cp.rating, 0) AS rating,
            p.project_name, 
            f.username AS freelancer_name
            FROM completed_projects cp
            JOIN projects p ON cp.project_id = p.id
            JOIN freelancer f ON cp.freelancer_id = f.id
            WHERE cp.client_id = @cid";

                var cmd = new MySqlCommand(query, db._connection);
                cmd.Parameters.AddWithValue("@cid", clientId);
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            return null;
        }
    }
}
