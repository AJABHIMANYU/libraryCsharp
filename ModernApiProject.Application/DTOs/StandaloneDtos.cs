// Filename: ModernApiProject.Application/DTOs/StandaloneDtos.cs
using System;

namespace ModernApiProject.Application.DTOs
{
    // For logging in a customer or employee
    public class LoginRequestDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    // For renting an item
    public class RentItemRequestDto
    {
        public int CardId { get; set; }
        public string ItemId { get; set; }
        public DateTime ReturnDate { get; set; }
    }

    // For paying fines
    public class PayFinesRequestDto
    {
        public int CardId { get; set; }
        public decimal Money { get; set; }
    }

    // For updating customer info
    public class UpdateCustomerInfoRequestDto
    {
        public int CustomerId { get; set; }
        public int PhoneNumber { get; set; }
        public string Address { get; set; }
        public string NewPassword { get; set; }
    }
    
    // For handling a return (best practice to wrap even single parameters)
    public class HandleReturnsRequestDto
    {
        public string ItemId { get; set; }
    }
}