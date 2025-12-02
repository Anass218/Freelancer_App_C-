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
    public partial class BiddingSystem : Form
    {
        private int _projectId;
        private bool _isClient;
        private string _proposalFilePath;
        private FlowLayoutPanel _flpProposals;
        private int _freelancerId;
        private Proposal _existingProposal;
        private Project _projectDetails;
        public BiddingSystem()
        {
            InitializeComponent();
        }
        public BiddingSystem(int projectId)
        {
            InitializeComponent();
            Text = $"Bidding System For ProjectID: #{projectId}";
            _projectId = projectId;
            CheckUserType();
            InitializeUI();
            LoadContent();
        }

        private void BiddingSystem_Load(object sender, EventArgs e)
        {

        }
        private void CheckUserType()
        {
            using (var db = new DatabaseConnection())
            {
                if (db.OpenConnection())
                {
                    // Check client
                    var clientQuery = "SELECT COUNT(*) FROM client WHERE username = @username";
                    using (var cmd = new MySqlCommand(clientQuery, db._connection))
                    {
                        cmd.Parameters.AddWithValue("@username", Program.name);
                        _isClient = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }

                    // Get freelancer ID if not client
                    if (!_isClient)
                    {
                        _freelancerId = new Proposal().GetFreelancerId(Program.name);
                        _existingProposal = Proposal.GetFreelancerProposal(_projectId, _freelancerId);
                    }
                    else
                    {
                        // Load project details for the client
                        _projectDetails = Project.GetProjectById(_projectId);
                    }
                }
            }
        }

        private void InitializeUI()
        {
            this.Size = new Size(900, 700);
            this.BackColor = Color.White;

            if (_isClient)
            {
                InitializeClientUI();
            }
            else
            {
                InitializeFreelancerUI();
            }
        }

        private void InitializeClientUI()
        {
            _flpProposals = new FlowLayoutPanel
            {
                AutoScroll = true,
                Size = new Size(860, 620),
                Location = new Point(20, 60),
                BackColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitle = new Label
            {
                Text = "Received Proposals",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(_flpProposals);
        }

        private void InitializeFreelancerUI()
        {
            var mainPanel = new Panel
            {
                Size = new Size(800, 600),
                Location = new Point(50, 50),
                BackColor = Color.White
            };
            _projectDetails=Project.GetProjectById(_projectId);
            LoadProjectDetails();

            if (_existingProposal == null)
            {
                var lblTitle = new Label
                {
                    Text = "Submit Your Proposal",
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(20, 200)
                };

                var btnUpload = new Button
                {
                    Text = "Upload Proposal File",
                    Size = new Size(150, 30),
                    Location = new Point(20, 240),
                    BackColor = Color.Teal,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnUpload.Click += BtnUpload_Click;

                var lblFile = new Label
                {
                    AutoSize = true,
                    Location = new Point(180, 245),
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 9)
                };

                var btnSubmit = new Button
                {
                    Text = "Submit Proposal",
                    Size = new Size(150, 35),
                    Location = new Point(20, 280),
                    BackColor = Color.SteelBlue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnSubmit.Click += BtnSubmit_Click;
                mainPanel.Controls.Add(lblTitle);
                mainPanel.Controls.Add(btnUpload);
                mainPanel.Controls.Add(lblFile);
                mainPanel.Controls.Add(btnSubmit);
            }
            else
            {
                var statusColor = GetStatusColor(_existingProposal.BidStatus);
                var lblStatus = new Label
                {
                    Text = $"Current Status: {_existingProposal.BidStatus.ToUpper()}",
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = statusColor,
                    AutoSize = true,
                    Location = new Point(20, 200)
                };

                var lblFile = new Label
                {
                    Text = $"Submitted File: {Path.GetFileName(_existingProposal.ProposalPath)}",
                    Font = new Font("Segoe UI", 10),
                    Location = new Point(20, 240),
                    AutoSize = true
                };

                mainPanel.Controls.Add(lblStatus);
                mainPanel.Controls.Add(lblFile);
            }

            this.Controls.Add(mainPanel);
        }


        private void LoadContent()
        {
            if (_isClient)
            {
                LoadProposals();
            }
            else
            {
                LoadProjectDetails();
            }
        }

        private void LoadProjectDetails()
        {
            if (_projectDetails != null)
            {
                var lblProjectName = new Label
                {
                    Text = $"Project Name: {_projectDetails.Name}",
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(20, 20)
                };

                var lblProjectDescription = new Label
                {
                    Text = $"Description: {_projectDetails.Description}",
                    Font = new Font("Segoe UI", 12),
                    AutoSize = true,
                    Location = new Point(20, 60)
                };

                var lblProjectBudget = new Label
                {
                    Text = $"Budget: ${_projectDetails.Budget:0,0.00}",
                    Font = new Font("Segoe UI", 12),
                    AutoSize = true,
                    Location = new Point(20, 100)
                };

                var lblProjectDeadline = new Label
                {
                    Text = $"Deadline: {_projectDetails.Deadline:dd MMM yyyy}",
                    Font = new Font("Segoe UI", 12),
                    AutoSize = true,
                    Location = new Point(20, 140)
                };

                this.Controls.Add(lblProjectName);
                this.Controls.Add(lblProjectDescription);
                this.Controls.Add(lblProjectBudget);
                this.Controls.Add(lblProjectDeadline);
            }
        }

        private void BtnUpload_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Proposal File";
                ofd.Filter = "All files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string fileName = Path.GetFileName(ofd.FileName);
                        string relativeFolder = @"..\..\Proposals";
                        string fullPath = Path.Combine(Path.GetFullPath(relativeFolder), fileName);

                        Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
                        File.Copy(ofd.FileName, fullPath, true);

                        _proposalFilePath = Path.Combine(relativeFolder, fileName);
                        ((Control)sender).Parent.Controls.OfType<Label>().First().Text = $"✅ {fileName}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving file: {ex.Message}", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_proposalFilePath))
            {
                MessageBox.Show("Please upload a proposal file first.", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var proposal = new Proposal
                {
                    FreelancerId = _freelancerId,
                    ProjectId = _projectId,
                    ProposalPath = _proposalFilePath
                };

                proposal.Save();
                MessageBox.Show("Proposal submitted successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Submission failed: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProposals()
        {
            _flpProposals.Controls.Clear();

            try
            {
                var proposals = Proposal.GetProposalsByProjectId(_projectId);

                if (proposals.Count == 0)
                {
                    var lbl = new Label
                    {
                        Text = "No proposals received yet",
                        AutoSize = true,
                        Font = new Font("Segoe UI", 12),
                        ForeColor = Color.Gray,
                        Margin = new Padding(20)
                    };
                    _flpProposals.Controls.Add(lbl);
                    return;
                }

                foreach (var proposal in proposals)
                {
                    var card = CreateProposalCard(proposal);
                    _flpProposals.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading proposals: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateProposalCard(Proposal proposal)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                Size = new Size(840, 120),
                Margin = new Padding(10),
                Padding = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblFreelancer = new Label
            {
                Text = $"👤 {proposal.FreelancerName}",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };

            var lblSkills = new Label
            {
                Text = $"🛠 Skills: {TruncateText(proposal.Skills, 50)}",
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, 35),
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            var lblStatus = new Label
            {
                Text = $"Status: {proposal.BidStatus.ToUpper()}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(10, 60),
                AutoSize = true,
                ForeColor = GetStatusColor(proposal.BidStatus)
            };

            if (_isClient)
            {
                var btnViewProposal = new Button
                {
                    Text = "View Proposal",
                    Size = new Size(100, 30),
                    Location = new Point(630, 20),
                    BackColor = Color.Blue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Tag = proposal.Id
                };
                btnViewProposal.Click += (s, e) => ShowFreelancerDetails(proposal);

                var btnHire = new Button
                {
                    Text = "Hire",
                    Size = new Size(75, 30),
                    Location = new Point(740, 20),
                    BackColor = Color.Green,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Tag = proposal.Id
                };
                btnHire.Click += (s, e) => UpdateProposalStatus(proposal.Id, "hired");

                var btnReject = new Button
                {
                    Text = "Reject",
                    Size = new Size(75, 30),
                    Location = new Point(740, 60),
                    BackColor = Color.Red,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Tag = proposal.Id
                };
                btnReject.Click += (s, e) => UpdateProposalStatus(proposal.Id, "rejected");

                card.Controls.Add(btnViewProposal);
                card.Controls.Add(btnHire);
                card.Controls.Add(btnReject);
            }

            card.Controls.Add(lblFreelancer);
            card.Controls.Add(lblSkills);
            card.Controls.Add(lblStatus);

            return card;
        }

        private void ShowFreelancerDetails(Proposal proposal)
        {
            using (var dialog = new Form())
            {
                dialog.Text = "Freelancer Proposal Details";
                dialog.Size = new Size(500, 300);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.BackColor = Color.White;

                var lblFreelancerName = new Label { Text = $"Freelancer: {proposal.FreelancerName}", Font = new Font("Segoe UI", 12, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };
                var linkFacebook = new LinkLabel { Text = "Facebook Profile", AutoSize = true, Location = new Point(20, 60) };
                var linkInstagram = new LinkLabel { Text = "Instagram Profile", AutoSize = true, Location = new Point(20, 90) };

                linkFacebook.Click += (s, e) => System.Diagnostics.Process.Start(proposal.Facebook);
                linkInstagram.Click += (s, e) => System.Diagnostics.Process.Start(proposal.Instagram);

                var btnViewPortfolio = new Button { Text = "View Portfolio", Size = new Size(150, 30), Location = new Point(20, 130), BackColor = Color.SteelBlue, ForeColor = Color.White };
                var btnViewProposal = new Button { Text = "View Proposal", Size = new Size(150, 30), Location = new Point(200, 130), BackColor = Color.Teal, ForeColor = Color.White };

                btnViewPortfolio.Click += (s, e) => System.Diagnostics.Process.Start(proposal.Portfolio);
                btnViewProposal.Click += (s, e) => System.Diagnostics.Process.Start(proposal.ProposalPath);

                dialog.Controls.Add(lblFreelancerName);
                dialog.Controls.Add(linkFacebook);
                dialog.Controls.Add(linkInstagram);
                dialog.Controls.Add(btnViewPortfolio);
                dialog.Controls.Add(btnViewProposal);

                dialog.ShowDialog();
            }
        }

        private void UpdateProposalStatus(int proposalId, string status)
        {
            try
            {
                var proposal = new Proposal { Id = proposalId };
                proposal.UpdateStatus(status);
                MessageBox.Show($"Proposal status updated to '{status}'", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProposals(); // Refresh the proposal list
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating status: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Color GetStatusColor(string status)
        {
            switch (status.ToLower())
            {
                case "hired": return Color.Green;
                case "rejected": return Color.Red;
                default: return Color.Gray;
            }
        }

        private string TruncateText(string text, int maxLength)
        {
            return text.Length > maxLength ? text.Substring(0, maxLength) + "..." : text;
        }
    }
}
