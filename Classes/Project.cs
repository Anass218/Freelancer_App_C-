using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Khin_Zaw_Oo_ADI.Classes
{
    internal class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime Deadline { get; set; }
        public decimal Budget { get; set; }
        public string Category { get; set; }
        public string FilePath { get; set; }
        public int ClientId { get; private set; }

        private readonly DatabaseConnection _db = new DatabaseConnection();

        
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new ArgumentException("Project name required");
            if (string.IsNullOrWhiteSpace(Description))
                throw new ArgumentException("Description required");
            if (Budget <= 0)
                throw new ArgumentException("Invalid budget amount");
            if (Deadline < DateTime.Today)
                throw new ArgumentException("Deadline cannot be in past");
            if (string.IsNullOrWhiteSpace(FilePath))
                throw new ArgumentException("Project file required");
        }

        
        public void Save()
        {
            Validate();
            ClientId = GetClientId(Program.name);

            using (_db)
            {
                if (_db.OpenConnection())
                {
                    const string query = @"INSERT INTO projects 
                        (project_name, project_description, project_deadline, 
                         project_budget, project_category, project_path, clientid)
                        VALUES (@name, @desc, @date, @budget, @cat, @path, @cid)";

                    using (var cmd = new MySqlCommand(query, _db._connection))
                    {
                        cmd.Parameters.AddWithValue("@name", Name);
                        cmd.Parameters.AddWithValue("@desc", Description);
                        cmd.Parameters.AddWithValue("@date", Deadline);
                        cmd.Parameters.AddWithValue("@budget", Budget);
                        cmd.Parameters.AddWithValue("@cat", Category);
                        cmd.Parameters.AddWithValue("@path", FilePath);
                        cmd.Parameters.AddWithValue("@cid", ClientId);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        
        public int GetClientId(string username)
        {
            using (var db = new DatabaseConnection())
            {
                if (db.OpenConnection())
                {
                    using (var cmd = new MySqlCommand("SELECT id FROM client WHERE username = @user", db._connection))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                throw new Exception("Database connection failed");
            }
        }

        
        public static void SaveProjectFile(OpenFileDialog dialog, ref string targetPath, Label statusLabel)
        {
            try
            {
                string fileName = Path.GetFileName(dialog.FileName);
                string relativeFolder = @"..\..\Projects";
                string fullPath = Path.Combine(Path.GetFullPath(relativeFolder), fileName);

                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

                if (!File.Exists(fullPath))
                {
                    File.Copy(dialog.FileName, fullPath, false);
                }

                targetPath = Path.Combine(relativeFolder, fileName);
                statusLabel.Text = $"✅ {fileName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static List<Project> GetProjectsByClientId(int clientId)
        {
            var projects = new List<Project>();
            using (var db = new DatabaseConnection())
            {
                if (db.OpenConnection())
                {
                    const string query = @"SELECT id, project_name, project_description, 
                                         project_deadline, project_budget, project_category, 
                                         project_path FROM projects WHERE clientid = @cid ORDER BY id DESC";

                    using (var cmd = new MySqlCommand(query, db._connection))
                    {
                        cmd.Parameters.AddWithValue("@cid", clientId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                projects.Add(new Project
                                {
                                    Id = reader.GetInt32("id"),
                                    Name = reader.GetString("project_name"),
                                    Description = reader.GetString("project_description"),
                                    Deadline = reader.GetDateTime("project_deadline"),
                                    Budget = (decimal)reader.GetDouble("project_budget"),
                                    Category = reader.GetString("project_category"),
                                    FilePath = reader.GetString("project_path")
                                });
                            }
                        }
                    }
                }
            }
            return projects;
        }
        public static Project GetProjectById(int projectId)
        {
            using (var db = new DatabaseConnection())
            {
                if (db.OpenConnection())
                {
                    const string query = @"SELECT id, project_name, project_description, 
                                 project_deadline, project_budget, project_category, 
                                 project_path FROM projects WHERE id = @pid";

                    using (var cmd = new MySqlCommand(query, db._connection))
                    {
                        cmd.Parameters.AddWithValue("@pid", projectId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Project
                                {
                                    Id = reader.GetInt32("id"),
                                    Name = reader.GetString("project_name"),
                                    Description = reader.GetString("project_description"),
                                    Deadline = reader.GetDateTime("project_deadline"),
                                    Budget = (decimal)reader.GetDouble("project_budget"),
                                    Category = reader.GetString("project_category"),
                                    FilePath = reader.GetString("project_path")
                                };
                            }
                        }
                    }
                }
            }
            return null; // Return null if no project is found
        }
    }
}
