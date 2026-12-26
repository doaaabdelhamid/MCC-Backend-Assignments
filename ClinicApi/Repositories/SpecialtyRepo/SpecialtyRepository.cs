using ClinicApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicApi.Repositories.SpecialtyRepo
{
    public class SpecialtyRepository : ISpecialtyRepository
    {
        private readonly AppDbContext _context;

        public SpecialtyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Specialty specialty)
        {
            await _context.Specialties.AddAsync(specialty);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var specialty = await _context.Specialties.FindAsync(id);
            if (specialty is null) return;

            _context.Specialties.Remove(specialty);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Specialty>> GetAllAsync()
        => await _context.Specialties.AsNoTracking().ToListAsync();

        public async Task<Specialty?> GetByIdAsync(int id)
        => await _context.Specialties.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

        public async Task UpdateAsync(Specialty specialty)
        {
            _context.Specialties.Update(specialty);
            await _context.SaveChangesAsync();
        }
    }
}
