namespace NeveTirzahPrison
{
    public class DisciplineReportRecord
    {
        public int Id { get; set; }
        public int PrisonerId { get; set; }
        public int? StaffId { get; set; }
        public string ReportNumber { get; set; } = string.Empty;
        public DateTimeOffset IncidentDate { get; set; }
        public DateTimeOffset IssueDate { get; set; }
        public string ReviewStatus { get; set; } = "Open";
        public string ReportJson { get; set; } = "{}";
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset UpdatedAtUtc { get; set; }
    }
}
