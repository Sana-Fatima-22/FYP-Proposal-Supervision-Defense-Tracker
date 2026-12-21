using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FYPTracker.Models;

namespace FYPTracker.Forms
{
    public partial class frmPanelScheduler : Form
    {
        private ComboBox cmbGroup = new();
        private TextBox txtRoom = new();

        private DateTimePicker dtpDate = new();
        private DateTimePicker dtpStart = new();
        private DateTimePicker dtpEnd = new();

        private DataGridView dgvPanels = new();

        public frmPanelScheduler()
        {
            InitializeComponent();
            Controls.Clear();

            Text = "Defense Panel Scheduler";
            ClientSize = new Size(900, 620);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.WhiteSmoke;

            AddLabel("Project Group", 25, 25);
            cmbGroup.Location = new Point(180, 25);
            cmbGroup.Width = 300;
            cmbGroup.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbGroup.DataSource = TrackerData.Groups
                .Select(g => g.GroupCode).ToList();

            Controls.Add(cmbGroup);

            AddLabel("Defense Date", 25, 65);
            dtpDate.Location = new Point(180, 65);
            dtpDate.Width = 300;
            dtpDate.Format = DateTimePickerFormat.Short;
            Controls.Add(dtpDate);

            AddLabel("Start Time", 25, 105);
            ConfigureTime(dtpStart, 180, 105);
            dtpStart.Value = DateTime.Today.AddHours(9);

            AddLabel("End Time", 25, 145);
            ConfigureTime(dtpEnd, 180, 145);
            dtpEnd.Value = DateTime.Today.AddHours(10);

            AddLabel("Room Number", 25, 185);
            txtRoom.Location = new Point(180, 185);
            txtRoom.Width = 300;
            Controls.Add(txtRoom);

            Button btnSchedule = new()
            {
                Text = "Schedule Defense",
                Location = new Point(180, 230),
                Size = new Size(175, 38),
                BackColor = Color.FromArgb(25, 49, 83),
                ForeColor = Color.White
            };

            btnSchedule.Click += SchedulePanel;
            Controls.Add(btnSchedule);

            dgvPanels.Location = new Point(25, 290);
            dgvPanels.Size = new Size(850, 300);
            dgvPanels.ReadOnly = true;
            dgvPanels.AllowUserToAddRows = false;

            dgvPanels.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(dgvPanels);
            RefreshGrid();
        }
        private void frmPanelScheduler_Load(object sender, EventArgs e)
        {
            // Form load event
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

        private void ConfigureTime(DateTimePicker picker, int x, int y)
        {
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "hh:mm tt";
            picker.ShowUpDown = true;
            picker.Location = new Point(x, y);
            picker.Width = 300;

            Controls.Add(picker);
        }

        private void SchedulePanel(object sender, EventArgs e)
        {
            if (cmbGroup.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtRoom.Text))
            {
                MessageBox.Show(
                    "Select group and enter room number.");
                return;
            }

            string code = cmbGroup.SelectedItem.ToString();

            int groupId = TrackerData.Groups
                .First(g => g.GroupCode == code).Id;

            DateTime date = dtpDate.Value.Date;
            DateTime start = date.Add(dtpStart.Value.TimeOfDay);
            DateTime end = date.Add(dtpEnd.Value.TimeOfDay);

            string room = txtRoom.Text.Trim().ToUpperInvariant();

            if (date < DateTime.Today)
            {
                MessageBox.Show("Cannot schedule a past date.");
                return;
            }

            if (end <= start)
            {
                MessageBox.Show(
                    "End time must be after start time.");
                return;
            }

            if (date.DayOfWeek == DayOfWeek.Saturday ||
                date.DayOfWeek == DayOfWeek.Sunday)
            {
                MessageBox.Show(
                    "Defense cannot be scheduled on weekends.");
                return;
            }

            if (TrackerData.BlackoutDates.Any(
                d => d.Date == date))
            {
                MessageBox.Show("This is a blackout date.");
                return;
            }

            Proposal latest = TrackerData.Proposals
                .Where(p => p.GroupId == groupId)
                .OrderByDescending(p => p.Version)
                .FirstOrDefault();

            if (latest == null || latest.Status != "Approved")
            {
                MessageBox.Show(
                    "Only groups with approved proposals " +
                    "can schedule a defense.");
                return;
            }

            bool roomClash = TrackerData.Panels.Any(p =>
                p.Room == room &&
                start < p.End &&
                end > p.Start);

            if (roomClash)
            {
                MessageBox.Show(
                    "Room is already booked at this time.");
                return;
            }

            bool groupClash = TrackerData.Panels.Any(p =>
                p.GroupId == groupId &&
                start < p.End &&
                end > p.Start);

            if (groupClash)
            {
                MessageBox.Show(
                    "Group already has a defense at this time.");
                return;
            }

            TrackerData.Panels.Add(new DefensePanel
            {
                Id = TrackerData.Panels.Count + 1,
                GroupId = groupId,
                Room = room,
                Start = start,
                End = end
            });

            MessageBox.Show("Defense scheduled successfully.");

            txtRoom.Clear();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvPanels.DataSource = TrackerData.Panels
                .Select(p => new
                {
                    p.Id,
                    p.GroupId,
                    p.Room,
                    p.Start,
                    p.End
                }).ToList();
        }
    }
}