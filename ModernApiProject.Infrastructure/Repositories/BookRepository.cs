using Microsoft.EntityFrameworkCore;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;
using ModernApiProject.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly ApplicationDbContext _context;

        public BookRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Book?> GetByIdAsync(string bookId)
        {
            return await _context.Set<Book>().FindAsync(bookId);
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Set<Book>().ToListAsync();
        }

        public async Task AddAsync(Book book)
        {
            await _context.Set<Book>().AddAsync(book);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Book book)
        {
            _context.Entry(book).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string bookId)
        {
            var bookToDelete = await GetByIdAsync(bookId);
            if (bookToDelete != null)
            {
                _context.Set<Book>().Remove(bookToDelete);
                await _context.SaveChangesAsync();
            }
        }
    }
}