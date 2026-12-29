using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NeveTirzahPrison;
using NeveTirzhaPrisoner.API.Models;
using NeveTirzhaPrisoner.Core.Services;

namespace NeveTirzahPrison.Controllers
{
    [Route("api/discipline-reports")]
    [ApiController]
    public class DisciplineReportsController : ControllerBase
    {
        private static readonly HashSet<string> ReviewStatuses = new(
            new[] { "Open", "Under Review", "Appeal Requested", "Closed", "Follow-up" },
            StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> ConsequenceTypes = new(
            new[]
            {
                "Verbal warning",
                "Written reprimand",
                "Counseling referral",
                "Wellness / medical review",
                "Restorative conference",
                "Supervisor review",
                "Safety plan / check-in",
                "Education / skills referral",
                "No action — insufficient evidence"
            },
            StringComparer.OrdinalIgnoreCase);
        private static readonly JsonSerializerOptions JsonOptions =
            new(JsonSerializerDefaults.Web);

        private readonly IDisciplineReportService _reportService;
        private readonly IPrisonerService _prisonerService;
        private readonly IPrisonerGuardService _staffService;

        public DisciplineReportsController(
            IDisciplineReportService reportService,
            IPrisonerService prisonerService,
            IPrisonerGuardService staffService)
        {
            _reportService = reportService;
            _prisonerService = prisonerService;
            _staffService = staffService;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] int? prisonerId = null)
        {
            return Ok(_reportService.GetAll(prisonerId).Select(ToResponse));
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var report = _reportService.GetById(id);
            return report == null ? NotFound() : Ok(ToResponse(report));
        }

        [HttpPost]
        public IActionResult Create([FromBody] DisciplineReportData data)
        {
            var validationError = Validate(data);
            if (validationError != null)
                return BadRequest(validationError);

            var now = DateTimeOffset.UtcNow;
            var report = _reportService.Create(new DisciplineReportRecord
            {
                PrisonerId = data.PrisonerId,
                StaffId = data.StaffId,
                ReportNumber = $"DR-{now:yyyyMMdd}-{Guid.NewGuid():N}",
                IncidentDate = data.IncidentDate,
                IssueDate = data.IssueDate,
                ReviewStatus = data.ReviewStatus,
                ReportJson = JsonSerializer.Serialize(data, JsonOptions),
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            });

            return CreatedAtAction(nameof(GetById), new { id = report.Id }, ToResponse(report));
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] DisciplineReportData data)
        {
            var existing = _reportService.GetById(id);
            if (existing == null)
                return NotFound();

            var validationError = Validate(data);
            if (validationError != null)
                return BadRequest(validationError);

            var updated = _reportService.Update(new DisciplineReportRecord
            {
                Id = id,
                PrisonerId = data.PrisonerId,
                StaffId = data.StaffId,
                ReportNumber = existing.ReportNumber,
                IncidentDate = data.IncidentDate,
                IssueDate = data.IssueDate,
                ReviewStatus = data.ReviewStatus,
                ReportJson = JsonSerializer.Serialize(data, JsonOptions),
                UpdatedAtUtc = DateTimeOffset.UtcNow
            });

            return updated == null ? NotFound() : Ok(ToResponse(updated));
        }

        private string? Validate(DisciplineReportData data)
        {
            if (_prisonerService.GetById(data.PrisonerId) == null)
                return "The selected resident does not exist.";

            if (data.StaffId.HasValue && _staffService.GetById(data.StaffId.Value) == null)
                return "The selected staff member does not exist.";

            if (data.IncidentDate == default || data.IssueDate == default)
                return "Incident date and report date are required.";

            if (!ReviewStatuses.Contains(data.ReviewStatus))
                return "Choose a valid review status.";

            if (string.IsNullOrWhiteSpace(data.InfractionType) || data.InfractionType.Length > 200)
                return "Choose an infraction type.";

            if (string.IsNullOrWhiteSpace(data.Summary) || data.Summary.Length > 10000)
                return "A summary is required and must be 10,000 characters or fewer.";

            if (data.ConsequenceTypes == null || data.Categories == null || data.FollowUps == null ||
                data.WelfareReview == null || data.AdditionalNotes == null)
                return "The report contains invalid or missing structured data.";

            if (data.ConsequenceTypes.Count > 10)
                return "Choose no more than 10 consequence types.";

            if (data.ConsequenceTypes.Any(consequence => !ConsequenceTypes.Contains(consequence)))
                return "Choose consequence types from the supported response and review options.";

            if (data.Categories.Count > 30 || data.FollowUps.Count > 50 ||
                data.AdditionalNotes.Length > 10000 ||
                data.Categories.Any(category => category == null || category.Length > 100) ||
                data.FollowUps.Any(action => action == null ||
                    string.IsNullOrWhiteSpace(action.Description) || action.Description.Length > 500))
                return "The report contains more entries or text than allowed.";

            return null;
        }

        private static object ToResponse(DisciplineReportRecord report)
        {
            var data = JsonSerializer.Deserialize<DisciplineReportData>(
                report.ReportJson, JsonOptions)
                ?? throw new InvalidOperationException("Stored discipline report data is invalid.");

            return new
            {
                id = report.Id,
                reportNumber = report.ReportNumber,
                prisonerId = report.PrisonerId,
                staffId = report.StaffId,
                incidentDate = report.IncidentDate,
                issueDate = report.IssueDate,
                reviewStatus = report.ReviewStatus,
                createdAtUtc = report.CreatedAtUtc,
                updatedAtUtc = report.UpdatedAtUtc,
                data
            };
        }
    }
}
