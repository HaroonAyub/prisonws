using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using NeveTirzahPrison;
using NeveTirzhaPrisoner.API.Models;
using NeveTirzhaPrisoner.Core.Services;

namespace NeveTirzahPrison.Controllers
{
    [Route("api/resident-files")]
    [ApiController]
    public class ResidentFilesController : ControllerBase
    {
        private const int MaxPhotoDataLength = 2_000_000;
        private static readonly JsonSerializerOptions JsonOptions =
            new(JsonSerializerDefaults.Web);

        private readonly IResidentFileService _residentFileService;
        private readonly IPrisonerService _prisonerService;

        public ResidentFilesController(
            IResidentFileService residentFileService,
            IPrisonerService prisonerService)
        {
            _residentFileService = residentFileService;
            _prisonerService = prisonerService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_residentFileService.GetAll().Select(ToResponse));
        }

        [HttpGet("search")]
        public IActionResult Search(
            [FromQuery] string? query = null,
            [FromQuery] string? gender = null,
            [FromQuery] string? status = null)
        {
            if (query?.Length > 120 || gender?.Length > 40 || status?.Length > 40)
                return BadRequest("Search filters exceed the allowed length.");

            var files = _residentFileService.GetAll().ToDictionary(
                record => record.PrisonerId,
                record => Deserialize(record.ProfileJson));
            var rows = _prisonerService.Get()
                .Select(prisoner =>
                {
                    files.TryGetValue(prisoner.Id, out var file);
                    var searchText = string.Join(" ", new[]
                    {
                        prisoner.Name,
                        prisoner.Id.ToString(),
                        file?.AdcNumber,
                        file?.FirstName,
                        file?.MiddleInitial,
                        file?.LastName,
                        file?.Gender,
                        file?.Status,
                        file?.Institution,
                        file?.Unit
                    });
                    return new
                    {
                        prisoner,
                        file,
                        searchText
                    };
                })
                .Where(row =>
                    (string.IsNullOrWhiteSpace(query) ||
                     row.searchText.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(gender) ||
                     string.Equals(row.file?.Gender ?? "Unspecified", gender.Trim(), StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(status) ||
                     string.Equals(row.file?.Status ?? "Active", status.Trim(), StringComparison.OrdinalIgnoreCase)))
                .OrderBy(row => row.prisoner.Name)
                .Select(row => new
                {
                    id = row.prisoner.Id,
                    name = row.prisoner.Name,
                    dateBirth = row.prisoner.DateBirth,
                    yearsInPrison = row.prisoner.YearsInPrison,
                    religion = row.prisoner.Religion,
                    prisonGuard = row.prisoner.PrisonGuard == null
                        ? null
                        : new { id = row.prisoner.PrisonGuard.Id, name = row.prisoner.PrisonGuard.Name },
                    adcNumber = row.file?.AdcNumber,
                    firstName = row.file?.FirstName,
                    middleInitial = row.file?.MiddleInitial,
                    lastName = row.file?.LastName,
                    gender = row.file?.Gender ?? "Unspecified",
                    status = row.file?.Status ?? "Active",
                    institution = row.file?.Institution,
                    unit = row.file?.Unit
                });

            return Ok(rows);
        }

        [HttpGet("{prisonerId:int}")]
        public IActionResult GetByPrisonerId(int prisonerId)
        {
            var record = _residentFileService.GetByPrisonerId(prisonerId);
            return record == null ? NotFound() : Ok(ToResponse(record));
        }

        [HttpPut("{prisonerId:int}")]
        public IActionResult Save(int prisonerId, [FromBody] ResidentFileData data)
        {
            if (_prisonerService.GetById(prisonerId) == null)
                return NotFound("Resident not found.");

            if (data.PhotoData?.Length > MaxPhotoDataLength)
                return BadRequest("The photo is too large. Choose an image under 1.5 MB.");

            if (!string.IsNullOrEmpty(data.PhotoData) &&
                !Regex.IsMatch(
                    data.PhotoData,
                    @"\Adata:image/(?:png|jpeg|gif|webp);base64,[A-Za-z0-9+/]*={0,2}\z",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                return BadRequest("Photos must be PNG, JPEG, GIF, or WebP data images.");

            if (string.IsNullOrWhiteSpace(data.Status) || data.Status.Length > 40 ||
                data.AdcNumber?.Length > 40 ||
                data.FirstName?.Length > 100 ||
                data.LastName?.Length > 100)
                return BadRequest("One or more resident file fields exceed the allowed length.");

            if (data.Sentences == null || data.WorkAssignments == null || data.ProgramIds == null ||
                data.Sentences.Any(sentence => sentence == null) ||
                data.WorkAssignments.Any(assignment => assignment == null) ||
                data.Sentences.Count > 100 || data.WorkAssignments.Count > 100 ||
                data.ProgramIds.Count > 100 ||
                data.Sentences.Any(sentence =>
                    sentence.CommitmentNumber?.Length > 100 ||
                    sentence.County?.Length > 100 ||
                    sentence.CauseNumber?.Length > 100 ||
                    sentence.Status?.Length > 100 ||
                    sentence.OffenseType?.Length > 200 ||
                    sentence.Degree?.Length > 100) ||
                data.WorkAssignments.Any(assignment => assignment.Assignment?.Length > 200))
                return BadRequest("The resident file contains invalid list data.");

            var duplicateAdc = !string.IsNullOrWhiteSpace(data.AdcNumber) &&
                _residentFileService.GetAll().Any(record =>
                    record.PrisonerId != prisonerId &&
                    string.Equals(
                        Deserialize(record.ProfileJson).AdcNumber?.Trim(),
                        data.AdcNumber.Trim(),
                        StringComparison.OrdinalIgnoreCase));
            if (duplicateAdc)
                return Conflict("That ADC number is already assigned to another resident.");

            var saved = _residentFileService.Save(new ResidentFileRecord
            {
                PrisonerId = prisonerId,
                ProfileJson = JsonSerializer.Serialize(data, JsonOptions),
                UpdatedAtUtc = DateTimeOffset.UtcNow
            });

            return Ok(ToResponse(saved));
        }

        private static object ToResponse(ResidentFileRecord record) => new
        {
            prisonerId = record.PrisonerId,
            updatedAtUtc = record.UpdatedAtUtc,
            data = Deserialize(record.ProfileJson)
        };

        private static ResidentFileData Deserialize(string json)
        {
            return JsonSerializer.Deserialize<ResidentFileData>(json, JsonOptions)
                ?? throw new InvalidOperationException("Stored resident file data is invalid.");
        }
    }
}
