using NeveTirzahPrison;

namespace NeveTirzhaPrisoner.Core.Services
{
    public interface IDisciplineReportService
    {
        List<DisciplineReportRecord> GetAll(int? prisonerId);
        DisciplineReportRecord? GetById(int id);
        DisciplineReportRecord Create(DisciplineReportRecord record);
        DisciplineReportRecord? Update(DisciplineReportRecord record);
    }
}
