using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FYPTracker.Models;

namespace FYPTracker.Forms
{
    public partial class frmProposalConsole : Form
    {
        private ComboBox cmbGroup = new();
        private TextBox txtTitle = new();
        private RichTextBox txtAbstract = new();
        private TextBox txtComments = new();
        private DataGridView dgvProposals = new();

        public frmProposalConsole()
        {
            InitializeComponent();
            Controls.Clear();

            Text = "Proposal Console";
            ClientSize = new Size(950, 690);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.WhiteSmoke;

            AddLabel("Project Group", 25, 25);
            cmbGroup.Location = new Point(180, 25);
            cmbGroup.Width = 300;
            cmbGroup.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbGroup.DataSource = TrackerData.Groups
                .Select(g => g.GroupCode).ToList();

            Controls.Add(cmbGroup);

            AddLabel("Proposal Title", 25, 65);
            txtTitle.Location = new Point(180, 65);
            txtTitle.Width = 720;
            Controls.Add(txtTitle);

            AddLabel("Abstract", 25, 105);
            txtAbstract.Location = new Point(180, 105);
            txtAbstract.Size = new Size(720, 85);
            Controls.Add(txtAbstract);

            AddLabel("Review Comments", 25, 205);
            txtComments.Location = new Point(180, 205);
            txtComments.Size = new Size(720, 45);
            txtComments.Multiline = true;
            Controls.Add(txtComments);

            Button btnSubmit = MakeButton("Submit / Resubmit", 180);
            Button btnReview = MakeButton("Start Review", 355);
            Button btnRevision = MakeButton("Request Revision", 530);

            btnSubmit.Click += SubmitProposal;

            btnReview.Click += (s, e) =>
                ChangeStatus("Under_Review");

            btnRevision.Click += (s, e) =>
                ChangeStatus("Revision_Required");

            Controls.AddRange(new Control[]
            {
                btnSubmit, btnReview, btnRevision
            });

            dgvProposals.Location = new Point(25, 325);
            dgvProposals.Size = new Size(900, 330);
            dgvProposals.ReadOnly = true;
            dgvProposals.AllowUserToAddRows = false;
            dgvProposals.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProposals.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(dgvProposals);

            RefreshGrid();
        }

        private void AddLabel(string caption, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = caption,
                Location = new Point(x, y),
                AutoSize = true
            });
        }

        private Button MakeButton(string caption, int x)
        {
            return new Button
            {
                Text = caption,
                Location = new Point(x, 270),
                Size = new Size(165, 38),
                BackColor = Color.FromArgb(25, 49, 83),
                ForeColor = Color.White
            };
        }

        private void SubmitProposal(object sender, EventArgs e)
        {
            if (cmbGroup.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtAbstract.Text))
            {
                MessageBox.Show(
                    "Select a group and enter title and abstract.");
                return;
            }

            if (DateTime.Today > TrackerData.ProposalDeadline)
            {
                MessageBox.Show("Proposal deadline has passed.");
                return;
            }

            string code = cmbGroup.SelectedItem.ToString();

            int groupId = TrackerData.Groups
                .First(g => g.GroupCode == code).Id;

            Proposal latest = TrackerData.Proposals
                .Where(p => p.GroupId == groupId)
                .OrderByDescending(p => p.Version)
                .FirstOrDefault();

            if (latest != null &&
                latest.Status != "Revision_Required")
            {
                MessageBox.Show(
                    "A proposal already exists. " +
                    "A revision must be requested first.");
                return;
            }

            int version = latest == null ? 1 : latest.Version + 1;

            if (version > TrackerData.MaxRevisions + 1)
            {
                MessageBox.Show("Maximum revisions reached.");
                return;
            }

            TrackerData.Proposals.Add(new Proposal
            {
                Id = TrackerData.Proposals.Count + 1,
                GroupId = groupId,
                Title = txtTitle.Text.Trim(),
                Abstract = txtAbstract.Text.Trim(),
                Version = version,
                Status = "Submitted"
            });

            MessageBox.Show("Proposal submitted successfully.");

            txtTitle.Clear();
            txtAbstract.Clear();
            txtComments.Clear();

            RefreshGrid();
        }

        private void ChangeStatus(string newStatus)
        {
            if (dgvProposals.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a proposal.");
                return;
            }

            int id = Convert.ToInt32(
                dgvProposals.SelectedRows[0].Cells["Id"].Value);

            Proposal proposal = TrackerData.Proposals
                .First(p => p.Id == id);

            bool valid =
                (proposal.Status == "Submitted" &&
                 newStatus == "Under_Review") ||
                (proposal.Status == "Under_Review" &&
                 newStatus == "Revision_Required");

            if (!valid)
            {
                MessageBox.Show("Invalid status transition.");
                return;
            }

            if (newStatus == "Revision_Required" &&
                string.IsNullOrWhiteSpace(txtComments.Text))
            {
                MessageBox.Show("Enter review comments.");
                return;
            }

            proposal.Status = newStatus;
            proposal.Comments = txtComments.Text.Trim();

            MessageBox.Show("Proposal status updated.");
            txtComments.Clear();
            RefreshGrid();
        }

        private void frmProposalConsole_Load(object sender, EventArgs e)
        {
            // Form load event
        }
        private void RefreshGrid()
        {
            dgvProposals.DataSource = TrackerData.Proposals
                .Select(p => new
                {
                    p.Id,
                    p.GroupId,
                    p.Title,
                    p.Version,
                    p.Status,
                    p.Comments
                }).ToList();
        }
    }
}