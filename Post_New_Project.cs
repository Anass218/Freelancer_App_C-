using Khin_Zaw_Oo_ADI.Classes;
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
    public partial class Post_New_Project : UserControl
    {
        private MonthCalendar calendar = new MonthCalendar();
        private string projectFilePath = "";
        public Post_New_Project()
        {
            InitializeComponent();
            InitializeCalendar();
        }
        private void InitializeCalendar()
        {
            calendar.Visible = false;
            calendar.MaxSelectionCount = 1;
            calendar.Location = new Point(
                button_open_calendar.Left,
                button_open_calendar.Bottom + 10
            );
            calendar.DateSelected += (s, e) =>
            {
                lbl_date.Text = calendar.SelectionStart.ToString("yyyy-MM-dd");
                calendar.Hide();
            };
            this.Controls.Add(calendar);
            calendar.BringToFront();
        }

        private void button_post_project_Click(object sender, EventArgs e)
        {
            try
            {
                // Parse inputs first
                if (!decimal.TryParse(txt_project_budget.Text, out decimal budget))
                {
                    throw new ArgumentException("Invalid budget format");
                }

                if (!DateTime.TryParse(lbl_date.Text, out DateTime deadline))
                {
                    throw new ArgumentException("Invalid deadline format");
                }

                var project = new Project
                {
                    Name = txt_project_name.Text,
                    Description = txt_project_description.Text,
                    Deadline = deadline,
                    Budget = budget,
                    Category = txt_project_category.Text,
                    FilePath = projectFilePath
                };

                project.Save();
                ClearForm();
                MessageBox.Show("Project posted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                // Catch specific validation errors
                MessageBox.Show($"Validation Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // General errors
                MessageBox.Show($"Posting Failed: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_open_calendar_Click(object sender, EventArgs e)
        {
            calendar.Visible = !calendar.Visible;
        }

        private void button_browse_projects_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "ZIP files (*.zip)|*.zip";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = "";
                    Project.SaveProjectFile(ofd, ref filePath, lbl_project_file);
                    this.projectFilePath = filePath;
                }
            }
        }
        private void ClearForm()
        {
            txt_project_name.Clear();
            txt_project_description.Clear();
            txt_project_budget.Clear();
            txt_project_category.Clear();
            lbl_date.Text = "Choose Date";
            lbl_project_file.Text = "No file selected";
            projectFilePath = "";
        }
    }
}
