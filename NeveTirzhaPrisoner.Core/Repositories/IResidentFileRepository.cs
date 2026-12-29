using NeveTirzahPrison;

namespace NeveTirzhaPrisoner.Core.Repositories
{
    public interface IResidentFileRepository
    {
        List<ResidentFileRecord> GetAll();
        ResidentFileRecord? GetByPrisonerId(int prisonerId);
        ResidentFileRecord Save(ResidentFileRecord record);
    }
}
