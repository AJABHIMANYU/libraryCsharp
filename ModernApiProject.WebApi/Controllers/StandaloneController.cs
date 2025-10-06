using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Application.DTOs; // This using statement is now critical
using System;

namespace ModernApiProject.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StandaloneController : ControllerBase
    {
        private readonly IStandaloneService _standaloneService;

        public StandaloneController(IStandaloneService standaloneService)
        {
            _standaloneService = standaloneService;
        }

        // --- CORRECTED ---
        [HttpPost("loginCustomer")]
        public async Task<IActionResult> LoginCustomerAsync([FromBody] LoginRequestDto request)
        {
            await _standaloneService.LoginCustomerAsync(request.Username, request.Password);
            return Ok("Login attempt processed.");
        }

        // --- CORRECTED ---
        [HttpPost("loginEmployee")]
        public async Task<IActionResult> LoginEmployeeAsync([FromBody] LoginRequestDto request)
        {
            await _standaloneService.LoginEmployeeAsync(request.Username, request.Password);
            return Ok("Login attempt processed.");
        }

        // This was correct, no changes needed
        [HttpGet("viewItem/{itemId}")]
        public async Task<IActionResult> ViewItemAsync(string itemId)
        {
            await _standaloneService.ViewItemAsync(itemId);
            return Ok();
        }

        // This was correct, no changes needed
        [HttpGet("customerAccount/{customerId}")]
        public async Task<IActionResult> CustomerAccountAsync(int customerId)
        {
            await _standaloneService.CustomerAccountAsync(customerId);
            return Ok();
        }

        // --- CORRECTED ---
        [HttpPost("rentItem")]
        public async Task<IActionResult> RentItemAsync([FromBody] RentItemRequestDto request)
        {
            await _standaloneService.RentItemAsync(request.CardId, request.ItemId, request.ReturnDate);
            return Ok();
        }

        // --- CORRECTED ---
        [HttpPost("payFines")]
        public async Task<IActionResult> PayFinesAsync([FromBody] PayFinesRequestDto request)
        {
            await _standaloneService.PayFinesAsync(request.CardId, request.Money);
            return Ok();
        }

        // --- CORRECTED ---
        [HttpPut("updateCustomerInfo")]
        public async Task<IActionResult> UpdateCustomerInfoAsync([FromBody] UpdateCustomerInfoRequestDto request)
        {
            await _standaloneService.UpdateCustomerInfoAsync(request.CustomerId, request.PhoneNumber, request.Address, request.NewPassword);
            return Ok();
        }

        // This was correct, no changes needed
        [HttpPost("addCustomer")]
        public async Task<IActionResult> AddCustomerAsync([FromBody] CustomerDto customerDto)
        {
            await _standaloneService.AddCustomerAsync(customerDto);
            return Ok();
        }

        // This was correct, no changes needed
        [HttpGet("allMedia/{mediaType}")]
        public async Task<IActionResult> AllMediaAsync(string mediaType)
        {
            await _standaloneService.AllMediaAsync(mediaType);
            return Ok();
        }

        // --- CORRECTED ---
        [HttpPost("handleReturns")]
        public async Task<IActionResult> HandleReturnsAsync([FromBody] HandleReturnsRequestDto request)
        {
            await _standaloneService.HandleReturnsAsync(request.ItemId);
            return Ok();
        }

        // This was correct, no changes needed
        [HttpPost("addBook")]
        public async Task<IActionResult> AddBookAsync([FromBody] BookDto bookDto)
        {
            await _standaloneService.AddBookAsync(bookDto);
            return Ok();
        }

        // This was correct, no changes needed
        [HttpDelete("removeItem/{itemId}")]
        public async Task<IActionResult> RemoveItemAsync(string itemId)
        {
            await _standaloneService.RemoveItemAsync(itemId);
            return Ok();
        }

        // This was correct, no changes needed
        // Replace the old ViewCustomerAsync method in the controller with this one

        [HttpGet("viewCustomer/{customerId}")]
        public async Task<IActionResult> ViewCustomerAsync(int customerId)
        {
            // 1. Call the service and GET the result
            var customerDto = await _standaloneService.ViewCustomerAsync(customerId);

            // 2. Check if the service found a customer
            if (customerDto == null)
            {
                // If not, return a 404 Not Found, which is more accurate than a generic error.
                return NotFound($"Customer with ID {customerId} not found.");
            }

            // 3. If a customer was found, return it in the response body.
            // The Ok() method will automatically convert it to JSON.
            return Ok(customerDto); 
        }
    }
}