using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProject.Domain.Entities;

namespace ModernApiProject.Domain.Repositories
{
    public interface IVideoRepository
    {
        Task<Video> GetByIdAsync(string videoId);
        Task<IEnumerable<Video>> GetAllAsync();
        Task AddAsync(Video video);
        Task UpdateAsync(Video video);
        Task DeleteAsync(string videoId);
    }
}