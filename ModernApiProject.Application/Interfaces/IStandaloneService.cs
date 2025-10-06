using System.Threading.Tasks;
using ModernApiProject.Application.DTOs;

namespace ModernApiProject.Application.Interfaces
{
    public interface IStandaloneService
    {
        Task LoginCustomerAsync(string username, string password);
        Task LoginEmployeeAsync(string username, string password);
        Task ViewItemAsync(string itemId);
        Task CustomerAccountAsync(int customerId);
        Task RentItemAsync(int cardId, string itemId, DateTime returnDate);
        Task PayFinesAsync(int cardId, decimal money);
        Task UpdateCustomerInfoAsync(int customerId, int phoneNumber, string address, string newPassword);
        Task AddCustomerAsync(CustomerDto customerDto);
        Task AllMediaAsync(string mediaType);
        Task HandleReturnsAsync(string itemId);
        Task AddBookAsync(BookDto bookDto);
        Task RemoveItemAsync(string itemId);
        Task<CustomerDto> ViewCustomerAsync(int customerId);
    }
}