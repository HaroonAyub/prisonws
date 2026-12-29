using NeveTirzahPrison;
using NeveTirzhaPrisoner.Core.Repositories;
using NeveTirzhaPrisoner.Core.Services;

namespace NeveTirzhaPrisoner.Service
{
    public class DisciplineReportService : IDisciplineReportService
    {
        private readonly IDisciplineReportRepository _repository;

        public DisciplineReportService(IDisciplineReportRepository repository)
        {
            _repository = repository;
        }

        public List<DisciplineReportRecord> GetAll(int? prisonerId) =>
            _repository.GetAll(prisonerId);

        public DisciplineReportRecord? GetById(int id) =>
            _repository.GetById(id);

        public DisciplineReportRecord Create(DisciplineReportRecord record) =>
            _repository.Create(record);

        public DisciplineReportRecord? Update(DisciplineReportRecord record) =>
            _repository.Update(record);
    }
}
