using Microsoft.EntityFrameworkCore;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;
using ModernApiProject.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class VideoRepository : IVideoRepository
    {
        private readonly ApplicationDbContext _context;

        public VideoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Video?> GetByIdAsync(string videoId)
        {
            return await _context.Set<Video>().FindAsync(videoId);
        }

        public async Task<IEnumerable<Video>> GetAllAsync()
        {
            return await _context.Set<Video>().ToListAsync();
        }

        public async Task AddAsync(Video video)
        {
            await _context.Set<Video>().AddAsync(video);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Video video)
        {
            _context.Entry(video).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string videoId)
        {
            var videoToDelete = await GetByIdAsync(videoId);
            if (videoToDelete != null)
            {
                _context.Set<Video>().Remove(videoToDelete);
                await _context.SaveChangesAsync();
            }
        }
    }
}