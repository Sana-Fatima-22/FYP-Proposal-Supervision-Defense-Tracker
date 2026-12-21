using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FYPTracker.Models;

namespace FYPTracker.Forms
{
    public partial class frmGroupRegistration : Form
    {
        private TextBox txtGroupCode = new();
        private TextBox txtMembers = new();
        private ComboBox cmbSupervisor = new();
        private DataGridView dgvGroups = new();

        public frmGroupRegistration()
        {
            InitializeComponent();
            Controls.Clear();

            Text = "Group Registration";
            ClientSize = new Size(900, 580);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.WhiteSmoke;

            AddLabel("Group Code", 25, 25);
            txtGroupCode.Location = new Point(190, 25);
            txtGroupCode.Width = 300;
            Controls.Add(txtGroupCode);

            AddLabel("Student Reg. Nos.", 25, 70);
            txtMembers.Location = new Point(190, 70);
            txtMembers.Width = 620;
            txtMembers.PlaceholderText =
                "Example: 23-CS-20, 23-CS-21";
            Controls.Add(txtMembers);

            AddLabel("Supervisor", 25, 115);
            cmbSupervisor.Location = new Point(190, 115);
            cmbSupervisor.Width = 300;
            cmbSupervisor.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbSupervisor.Items.AddRange(
                TrackerData.Faculty.ToArray());

            Controls.Add(cmbSupervisor);

            Button btnRegister = new()
            {
                Text = "Register Group",
                Location = new Point(190, 160),
                Size = new Size(160, 38),
                BackColor = Color.FromArgb(25, 49, 83),
                ForeColor = Color.White
            };

            btnRegister.Click += RegisterGroup;
            Controls.Add(btnRegister);

            dgvGroups.Location = new Point(25, 220);
            dgvGroups.Size = new Size(850, 330);
            dgvGroups.ReadOnly = true;
            dgvGroups.AllowUserToAddRows = false;
            dgvGroups.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(dgvGroups);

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

        private void RegisterGroup(object sender, EventArgs e)
        {
            string code = txtGroupCode.Text.Trim();

            string[] members = txtMembers.Text
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(m => m.Trim().ToUpperInvariant())
                .Where(m => m.Length > 0)
                .ToArray();

            if (code == "" || cmbSupervisor.SelectedItem == null)
            {
                MessageBox.Show(
                    "Enter group code and select supervisor.");
                return;
            }

            if (TrackerData.Groups.Any(g =>
                g.GroupCode.Equals(code,
                    StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Group code already exists.");
                return;
            }

            if (members.Length < TrackerData.MinGroupSize ||
                members.Length > TrackerData.MaxGroupSize)
            {
                MessageBox.Show(
                    $"Group must contain {TrackerData.MinGroupSize}" +
                    $" to {TrackerData.MaxGroupSize} students.");
                return;
            }

            if (members.Distinct().Count() != members.Length)
            {
                MessageBox.Show("Duplicate student in group.");
                return;
            }

            if (TrackerData.Groups.Any(g =>
                g.Members.Intersect(members).Any()))
            {
                MessageBox.Show(
                    "A student already belongs to another group.");
                return;
            }

            string supervisor = cmbSupervisor.SelectedItem.ToString();

            int load = TrackerData.Groups.Count(
                g => g.Supervisor == supervisor);

            if (load >= TrackerData.SupervisorQuota)
            {
                MessageBox.Show("Supervisor quota reached.");
                return;
            }

            TrackerData.Groups.Add(new ProjectGroup
            {
                Id = TrackerData.Groups.Count + 1,
                GroupCode = code,
                Members = members,
                Supervisor = supervisor
            });

            MessageBox.Show("Group registered successfully.");

            txtGroupCode.Clear();
            txtMembers.Clear();
            cmbSupervisor.SelectedIndex = -1;

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvGroups.DataSource = TrackerData.Groups
                .Select(g => new
                {
                    g.Id,
                    g.GroupCode,
                    Members = string.Join(", ", g.Members),
                    g.Supervisor
                }).ToList();
        }
        private void frmGroupRegistration_Load(object sender, EventArgs e)
        {
            // Form load event
        }
    }
}