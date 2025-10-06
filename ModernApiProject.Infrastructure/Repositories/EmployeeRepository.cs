using Microsoft.EntityFrameworkCore;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;
using ModernApiProject.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Employee?> GetByIdAsync(int employeeId)
        {
            return await _context.Set<Employee>().FindAsync(employeeId);
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _context.Set<Employee>().ToListAsync();
        }

        public async Task AddAsync(Employee employee)
        {
            await _context.Set<Employee>().AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Entry(employee).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int employeeId)
        {
            var employeeToDelete = await GetByIdAsync(employeeId);
            if (employeeToDelete != null)
            {
                _context.Set<Employee>().Remove(employeeToDelete);
                await _context.SaveChangesAsync();
            }
        }
    }
}