namespace NeveTirzhaPrisoner.API.Models
{
    /// <summary>Extended profile data linked to an existing resident record.</summary>
    public sealed record ResidentFileData
    {
        public string? AdcNumber { get; init; }
        public string? FirstName { get; init; }
        public string? MiddleInitial { get; init; }
        public string? LastName { get; init; }
        public string? Gender { get; init; }
        public string? Race { get; init; }
        public string? Height { get; init; }
        public int? Weight { get; init; }
        public string? HairColor { get; init; }
        public string? EyeColor { get; init; }
        public DateTimeOffset? AdmissionDate { get; init; }
        public string Status { get; init; } = "Active";
        public string? CustodyClass { get; init; }
        public string? InternalRisk { get; init; }
        public string? Institution { get; init; }
        public string? Unit { get; init; }
        public DateTimeOffset? LastMovement { get; init; }
        public DateTimeOffset? ProjectedRelease { get; init; }
        public string? ReleaseType { get; init; }
        public DateTimeOffset? PrisonRelease { get; init; }
        public string? PhotoData { get; init; }
        public string? RecordsOfficerName { get; init; }
        public List<SentenceEntry> Sentences { get; init; } = new();
        public List<WorkAssignmentEntry> WorkAssignments { get; init; } = new();
        public List<int> ProgramIds { get; init; } = new();
    }

    /// <summary>A sentence or commitment associated with a resident file.</summary>
    public sealed record SentenceEntry
    {
        public string? CommitmentNumber { get; init; }
        public int Years { get; init; }
        public int Months { get; init; }
        public string? County { get; init; }
        public string? CauseNumber { get; init; }
        public DateTimeOffset? OffenseDate { get; init; }
        public DateTimeOffset? SentenceDate { get; init; }
        public string? Status { get; init; }
        public string? OffenseType { get; init; }
        public string? Degree { get; init; }
    }

    /// <summary>A work assignment or completed activity associated with a resident file.</summary>
    public sealed record WorkAssignmentEntry
    {
        public DateTimeOffset? AssignedDate { get; init; }
        public DateTimeOffset? CompletedDate { get; init; }
        public string? Assignment { get; init; }
    }
}
