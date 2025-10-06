using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;
using ModernApiProject.Infrastructure.Data;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Customer> GetByIdAsync(int customerId)
        {
            return await _context.Set<Customer>().FindAsync(customerId);
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Set<Customer>().ToListAsync();
        }

        public async Task AddAsync(Customer customer)
        {
            await _context.Set<Customer>().AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        // --- MISSING METHOD ADDED ---
        public async Task UpdateAsync(Customer customer)
        {
            // Mark the entity as modified so EF Core knows to update it
            _context.Entry(customer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        // --- MISSING METHOD ADDED ---
        public async Task DeleteAsync(int customerId)
        {
            // First, find the customer to delete
            var customerToDelete = await _context.Set<Customer>().FindAsync(customerId);
            
            // If the customer exists, remove it and save changes
            if (customerToDelete != null)
            {
                _context.Set<Customer>().Remove(customerToDelete);
                await _context.SaveChangesAsync();
            }
        }
    }
}