using MelekProject.API.Contexts;
using MelekProject.API.Dtos;
using MelekProject.API.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace MelekProject.API.Services
{
    public class MelekService
    {
        private readonly AppDbContext _context;

        public MelekService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CreateMelekDto dto)
        {
            var entity = new Melek
            {
                FullName = dto.FullName,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(UpdateMelekDto dto)
        {
            var entity = await _context.Set<Melek>()
                .FirstOrDefaultAsync(x => x.Id == dto.Id);
        
            if (entity == null)
                return;
        
            if (dto.FullName != null)
                entity.FullName = dto.FullName;
        
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.Set<Melek>()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                return;

            entity.IsDeleted = true;

            await _context.SaveChangesAsync();
        }
    }
}