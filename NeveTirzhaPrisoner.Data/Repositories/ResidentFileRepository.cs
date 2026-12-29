using Microsoft.EntityFrameworkCore;
using NeveTirzahPrison;
using NeveTirzhaPrisoner.Core.Repositories;

namespace NeveTirzhaPrisoner.Data.Repositories
{
    public class ResidentFileRepository : IResidentFileRepository
    {
        private readonly DataContext _context;

        public ResidentFileRepository(DataContext context)
        {
            _context = context;
        }

        public List<ResidentFileRecord> GetAll()
        {
            return _context.ResidentFileRecords
                .AsNoTracking()
                .ToList()
                .OrderByDescending(record => record.UpdatedAtUtc)
                .ToList();
        }

        public ResidentFileRecord? GetByPrisonerId(int prisonerId)
        {
            return _context.ResidentFileRecords
                .AsNoTracking()
                .FirstOrDefault(record => record.PrisonerId == prisonerId);
        }

        public ResidentFileRecord Save(ResidentFileRecord record)
        {
            var existing = _context.ResidentFileRecords.Find(record.PrisonerId);
            if (existing == null)
            {
                _context.ResidentFileRecords.Add(record);
            }
            else
            {
                existing.ProfileJson = record.ProfileJson;
                existing.UpdatedAtUtc = record.UpdatedAtUtc;
                record = existing;
            }

            _context.SaveChanges();
            return record;
        }
    }
}
