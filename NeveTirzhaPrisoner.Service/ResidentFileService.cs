using NeveTirzahPrison;
using NeveTirzhaPrisoner.Core.Repositories;
using NeveTirzhaPrisoner.Core.Services;

namespace NeveTirzhaPrisoner.Service
{
    public class ResidentFileService : IResidentFileService
    {
        private readonly IResidentFileRepository _repository;

        public ResidentFileService(IResidentFileRepository repository)
        {
            _repository = repository;
        }

        public List<ResidentFileRecord> GetAll() => _repository.GetAll();

        public ResidentFileRecord? GetByPrisonerId(int prisonerId) =>
            _repository.GetByPrisonerId(prisonerId);

        public ResidentFileRecord Save(ResidentFileRecord record) =>
            _repository.Save(record);
    }
}
