namespace NeveTirzhaPrisoner.API.Models
{
    /// <summary>Incident facts and review information submitted for a discipline report.</summary>
    public sealed record DisciplineReportData
    {
        public int PrisonerId { get; init; }
        public int? StaffId { get; init; }
        public DateTimeOffset IncidentDate { get; init; }
        public DateTimeOffset IssueDate { get; init; }
        public string ReviewStatus { get; init; } = "Open";
        public string InfractionType { get; init; } = string.Empty;
        public List<string> ConsequenceTypes { get; init; } = new();
        public List<string> Categories { get; init; } = new();
        public string Summary { get; init; } = string.Empty;
        public string AppealWindow { get; init; } = string.Empty;
        public List<FollowUpAction> FollowUps { get; init; } = new();
        public WelfareReview WelfareReview { get; init; } = new();
        public string AdditionalNotes { get; init; } = string.Empty;
        public string OfficerAcknowledgement { get; init; } = string.Empty;
        public string ResidentAcknowledgement { get; init; } = string.Empty;
    }

    /// <summary>A tracked review or support follow-up action.</summary>
    public sealed record FollowUpAction
    {
        public string Description { get; init; } = string.Empty;
        public DateTimeOffset? DueDate { get; init; }
        public bool Completed { get; init; }
    }

    /// <summary>Procedural and welfare checks documented during report review.</summary>
    public sealed record WelfareReview
    {
        public bool MedicalReviewOffered { get; init; }
        public bool RightsAndAppealExplained { get; init; }
        public bool InterpreterOffered { get; init; }
        public bool SupervisorReviewCompleted { get; init; }
        public bool WitnessesAndEvidenceRecorded { get; init; }
    }
}
