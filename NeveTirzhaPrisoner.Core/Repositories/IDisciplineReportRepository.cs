using NeveTirzahPrison;

namespace NeveTirzhaPrisoner.Core.Repositories
{
    public interface IDisciplineReportRepository
    {
        List<DisciplineReportRecord> GetAll(int? prisonerId);
        DisciplineReportRecord? GetById(int id);
        DisciplineReportRecord Create(DisciplineReportRecord record);
        DisciplineReportRecord? Update(DisciplineReportRecord record);
    }
}
