using System;
using System.Collections.Generic;

namespace FYPTracker.Models
{
    public class ProjectGroup
    {
        public int Id { get; set; }
        public string GroupCode { get; set; } = "";
        public string[] Members { get; set; } = Array.Empty<string>();
        public string Supervisor { get; set; } = "";
    }

    public class Proposal
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public string Title { get; set; } = "";
        public string Abstract { get; set; } = "";
        public int Version { get; set; }
        public string Status { get; set; } = "Submitted";
        public string Comments { get; set; } = "";
    }

    public class DefensePanel
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public string Room { get; set; } = "";
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }

    public static class TrackerData
    {
        public static List<ProjectGroup> Groups { get; } = new();
        public static List<Proposal> Proposals { get; } = new();
        public static List<DefensePanel> Panels { get; } = new();

        public static List<string> Faculty { get; } = new()
        {
            "Faculty A",
            "Faculty B",
            "Faculty C",
            "Faculty D"
        };

        // Temporary policies for testing
        public static int MinGroupSize = 2;
        public static int MaxGroupSize = 4;
        public static int SupervisorQuota = 3;
        public static int MaxRevisions = 3;

        public static DateTime ProposalDeadline =
            DateTime.Today.AddMonths(1);

        public static List<DateTime> BlackoutDates { get; } = new();
    }
}