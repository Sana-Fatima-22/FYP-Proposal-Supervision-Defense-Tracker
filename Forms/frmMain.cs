using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FYPTracker.Models;

namespace FYPTracker.Forms
{
    public partial class frmMain : Form
    {
        private Label lblGroups = new();
        private Label lblProposals = new();
        private Label lblApproved = new();
        private Label lblPanels = new();

        public frmMain()
        {
            InitializeComponent();

            // Remove existing designer controls from view
            Controls.Clear();

            Text = "FYP Tracker - Dashboard";
            ClientSize = new Size(960, 520);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;

            Label heading = new()
            {
                Text = "FYP Management Dashboard",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 49, 83),
                Location = new Point(30, 20),
                AutoSize = true
            };

            Controls.Add(heading);

            CreateCard("Registered Groups", lblGroups, 30);
            CreateCard("Proposals", lblProposals, 255);
            CreateCard("Approved Proposals", lblApproved, 480);
            CreateCard("Defense Panels", lblPanels, 705);

            Button btnGroups = CreateButton("Group Registration", 30);
            Button btnProposals = CreateButton("Proposal Console", 255);
            Button btnPanels = CreateButton("Defense Scheduler", 480);

            btnGroups.Click += (s, e) =>
                OpenForm(new frmGroupRegistration());

            btnProposals.Click += (s, e) =>
                OpenForm(new frmProposalConsole());

            btnPanels.Click += (s, e) =>
                OpenForm(new frmPanelScheduler());

            Controls.AddRange(new Control[]
            {
                btnGroups, btnProposals, btnPanels
            });

            RefreshDashboard();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Form load event
        }
        private void CreateCard(string caption, Label value, int x)
        {
            Panel card = new()
            {
                Location = new Point(x, 100),
                Size = new Size(210, 120),
                BackColor = Color.White
            };

            Label lblCaption = new()
            {
                Text = caption,
                Location = new Point(12, 12),
                Font = new Font("Segoe UI", 11),
                AutoSize = true
            };

            value.Location = new Point(12, 45);
            value.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            value.ForeColor = Color.RoyalBlue;
            value.AutoSize = true;

            card.Controls.Add(lblCaption);
            card.Controls.Add(value);
            Controls.Add(card);
        }

        private Button CreateButton(string caption, int x)
        {
            Button btn = new()
            {
                Text = caption,
                Location = new Point(x, 265),
                Size = new Size(210, 45),
                BackColor = Color.FromArgb(25, 49, 83),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Controls.Add(btn);
            return btn;
        }

        private void OpenForm(Form form)
        {
            using (form)
            {
                form.ShowDialog(this);
            }

            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            lblGroups.Text = TrackerData.Groups.Count.ToString();

            lblProposals.Text = TrackerData.Proposals.Count
                .ToString();

            lblApproved.Text = TrackerData.Proposals.Count(
                p => p.Status == "Approved").ToString();

            lblPanels.Text = TrackerData.Panels.Count.ToString();
        }
    }
}