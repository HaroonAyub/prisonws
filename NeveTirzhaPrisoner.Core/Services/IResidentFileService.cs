using NeveTirzahPrison;

namespace NeveTirzhaPrisoner.Core.Services
{
    public interface IResidentFileService
    {
        List<ResidentFileRecord> GetAll();
        ResidentFileRecord? GetByPrisonerId(int prisonerId);
        ResidentFileRecord Save(ResidentFileRecord record);
    }
}
