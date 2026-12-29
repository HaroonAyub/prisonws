using Microsoft.EntityFrameworkCore;
using NeveTirzahPrison;
using NeveTirzhaPrisoner.Core.Repositories;

namespace NeveTirzhaPrisoner.Data.Repositories
{
    public class DisciplineReportRepository : IDisciplineReportRepository
    {
        private readonly DataContext _context;

        public DisciplineReportRepository(DataContext context)
        {
            _context = context;
        }

        public List<DisciplineReportRecord> GetAll(int? prisonerId)
        {
            var reports = _context.DisciplineReports.AsNoTracking();
            if (prisonerId.HasValue)
                reports = reports.Where(report => report.PrisonerId == prisonerId.Value);

            return reports
                .ToList()
                .OrderByDescending(report => report.IncidentDate)
                .ToList();
        }

        public DisciplineReportRecord? GetById(int id)
        {
            return _context.DisciplineReports
                .AsNoTracking()
                .FirstOrDefault(report => report.Id == id);
        }

        public DisciplineReportRecord Create(DisciplineReportRecord record)
        {
            _context.DisciplineReports.Add(record);
            _context.SaveChanges();
            return record;
        }

        public DisciplineReportRecord? Update(DisciplineReportRecord record)
        {
            var existing = _context.DisciplineReports.Find(record.Id);
            if (existing == null)
                return null;

            existing.PrisonerId = record.PrisonerId;
            existing.StaffId = record.StaffId;
            existing.ReportNumber = record.ReportNumber;
            existing.IncidentDate = record.IncidentDate;
            existing.IssueDate = record.IssueDate;
            existing.ReviewStatus = record.ReviewStatus;
            existing.ReportJson = record.ReportJson;
            existing.UpdatedAtUtc = record.UpdatedAtUtc;
            _context.SaveChanges();
            return existing;
        }

    }
}
