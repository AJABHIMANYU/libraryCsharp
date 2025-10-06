using System;
using System.Linq;
using System.Threading.Tasks;
using ModernApiProject.Application.DTOs;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;

namespace ModernApiProject.Application.Services
{
    public class StandaloneService : IStandaloneService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IVideoRepository _videoRepository;
        private readonly ICardRepository _cardRepository;
        private readonly IRentRepository _rentRepository;
        private readonly ILocationRepository _locationRepository;

        public StandaloneService(ICustomerRepository customerRepository, IEmployeeRepository employeeRepository, IBookRepository bookRepository, IVideoRepository videoRepository, ICardRepository cardRepository, IRentRepository rentRepository, ILocationRepository locationRepository)
        {
            _customerRepository = customerRepository;
            _employeeRepository = employeeRepository;
            _bookRepository = bookRepository;
            _videoRepository = videoRepository;
            _cardRepository = cardRepository;
            _rentRepository = rentRepository;
            _locationRepository = locationRepository;
        }

        public async Task LoginCustomerAsync(string username, string password)
        {
            var customer = await _customerRepository.GetAllAsync();
            var user = customer.FirstOrDefault(c => c.UserName == username);
            if (user == null || user.Password != password)
            {
                throw new ArgumentException("Incorrect username or password.");
            }
        }

        public async Task LoginEmployeeAsync(string username, string password)
        {
            var employees = await _employeeRepository.GetAllAsync();
            var user = employees.FirstOrDefault(e => e.UserName == username);
            if (user == null || user.Password != password)
            {
                throw new ArgumentException("Incorrect username or password.");
            }
        }

        public async Task ViewItemAsync(string itemId)
        {
            var book = await _bookRepository.GetByIdAsync(itemId);
            if (book != null)
            {
                // Output book details
                return;
            }

            var video = await _videoRepository.GetByIdAsync(itemId);
            if (video != null)
            {
                // Output video details
                return;
            }

            throw new ArgumentException("No book or video found with ID: " + itemId);
        }

        public async Task CustomerAccountAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new ArgumentException("Customer with ID " + customerId + " not found.");
            }

            var card = await _cardRepository.GetByIdAsync(customer.CardNumber);
            if (card == null)
            {
                throw new ArgumentException("Card not found for customer.");
            }

            // Output customer account details
        }

        public async Task RentItemAsync(int cardId, string itemId, DateTime returnDate)
        {
            var card = await _cardRepository.GetByIdAsync(cardId);
            if (card == null || card.Status != "A")
            {
                throw new ArgumentException("The user card " + cardId + " is blocked and cannot rent items.");
            }

            var book = await _bookRepository.GetByIdAsync(itemId);
            if (book != null && book.Availability == "A")
            {
                book.Availability = "O";
                await _bookRepository.UpdateAsync(book);
                await _rentRepository.AddAsync(new Rent { CardID = cardId, BookID = itemId, AppropriationDate = DateTime.Now, ReturnDate = returnDate });
                return;
            }

            var video = await _videoRepository.GetByIdAsync(itemId);
            if (video != null && video.Availability == "A")
            {
                video.Availability = "O";
                await _videoRepository.UpdateAsync(video);
                await _rentRepository.AddAsync(new Rent { CardID = cardId, VideoID = itemId, AppropriationDate = DateTime.Now, ReturnDate = returnDate });
                return;
            }

            throw new ArgumentException("Item " + itemId + " is not available for rent or does not exist.");
        }

        public async Task PayFinesAsync(int cardId, decimal money)
        {
            var card = await _cardRepository.GetByIdAsync(cardId);
            if (card == null)
            {
                throw new ArgumentException("Card with ID " + cardId + " not found.");
            }

            if (card.Fines <= 0)
            {
                throw new ArgumentException("This card has no outstanding fines.");
            }

            if (card.Fines < money)
            {
                card.Status = "A";
                card.Fines = 0;
            }
            else if (card.Fines == money)
            {
                card.Status = "A";
                card.Fines = 0;
            }
            else
            {
                card.Fines -= money;
            }

            await _cardRepository.UpdateAsync(card);
        }

        public async Task UpdateCustomerInfoAsync(int customerId, int phoneNumber, string address, string newPassword)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new ArgumentException("Customer " + customerId + " not found.");
            }

            customer.Phone = phoneNumber;
            customer.CustomerAddress = address;
            customer.Password = newPassword;

            await _customerRepository.UpdateAsync(customer);
        }

        // This is the only method you need to replace in StandaloneService.cs

public async Task AddCustomerAsync(CustomerDto customerDto)
{
    // Check if a customer with this ID already exists
    var existingCustomerById = await _customerRepository.GetByIdAsync(customerDto.CustomerID);
    if (existingCustomerById != null)
    {
        throw new ArgumentException($"Error: Customer with ID {customerDto.CustomerID} already exists.");
    }
    
    // Check if a card with this ID already exists
    var existingCard = await _cardRepository.GetByIdAsync(customerDto.CardNumber);
    if (existingCard != null)
    {
        throw new ArgumentException($"Error: Card with ID {customerDto.CardNumber} already exists.");
    }

    // 1. Create the new Card object
    var newCard = new Card
    {
        CardID = customerDto.CardNumber, // We are assigning the ID from the DTO
        Status = "A",
        Fines = 0
    };

    // 2. Create the new Customer object
    var newCustomer = new Customer
    {
        CustomerID = customerDto.CustomerID,
        Name = customerDto.Name,
        CustomerAddress = customerDto.CustomerAddress,
        Phone = customerDto.Phone,
        Password = customerDto.Password,
        UserName = customerDto.UserName,
        DateSignUp = DateTime.Now,
        CardNumber = customerDto.CardNumber // Set the foreign key
    };

    // 3. THE CRITICAL STEP: Link the two objects together in memory
    newCustomer.Card = newCard;

    // 4. Add the PARENT entity (Customer) to the repository. 
    // EF Core will automatically see the linked Card and save both correctly.
    await _customerRepository.AddAsync(newCustomer);
}

        public async Task AllMediaAsync(string mediaType)
        {
            if (mediaType.ToLower() == "books")
            {
                var books = await _bookRepository.GetAllAsync();
                // Output all books
            }
            else if (mediaType.ToLower() == "videos")
            {
                var videos = await _videoRepository.GetAllAsync();
                // Output all videos
            }
            else
            {
                throw new ArgumentException("Type incorrect, you must choose between 'books' or 'videos'.");
            }
        }

        public async Task HandleReturnsAsync(string itemId)
        {
            var rent = (await _rentRepository.GetAllAsync()).FirstOrDefault(r => r.BookID == itemId || r.VideoID == itemId);
            if (rent == null)
            {
                throw new ArgumentException("Item " + itemId + " is not currently rented or does not exist.");
            }

            await _rentRepository.DeleteAsync(rent.RentID);

            if (rent.BookID != null)
            {
                var book = await _bookRepository.GetByIdAsync(rent.BookID);
                if (book != null)
                {
                    book.Availability = "A";
                    await _bookRepository.UpdateAsync(book);
                }
            }
            else if (rent.VideoID != null)
            {
                var video = await _videoRepository.GetByIdAsync(rent.VideoID);
                if (video != null)
                {
                    video.Availability = "A";
                    await _videoRepository.UpdateAsync(video);
                }
            }
        }

        // Replace the old AddBookAsync method with this new one

public async Task AddBookAsync(BookDto bookDto)
{
    // 1. First, check if the Location exists in the database.
    var location = await _locationRepository.GetByIdAsync(bookDto.Address);
    if (location == null)
    {
        // If the location doesn't exist, we cannot add a book to it.
        throw new ArgumentException($"Error: Cannot add book. Location with address '{bookDto.Address}' does not exist.");
    }

    // 2. Now that we know the location is valid, create the book.
    var book = new Book
    {
        ISBN = bookDto.ISBN,
        BookID = bookDto.BookID,
        State = bookDto.State,
        Availability = "A",
        DebyCost = bookDto.DebyCost,
        LostCost = bookDto.LostCost,
        Address = bookDto.Address,
        Location = location // <-- This is the crucial link for Entity Framework
    };

    await _bookRepository.AddAsync(book);
}

        public async Task RemoveItemAsync(string itemId)
        {
            var book = await _bookRepository.GetByIdAsync(itemId);
            if (book != null)
            {
                await _bookRepository.DeleteAsync(itemId);
                return;
            }

            var video = await _videoRepository.GetByIdAsync(itemId);
            if (video != null)
            {
                await _videoRepository.DeleteAsync(itemId);
                return;
            }

            throw new ArgumentException("Item not found.");
        }

        // Replace the old ViewCustomerAsync method with this one

        public async Task<CustomerDto> ViewCustomerAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                // When no customer is found, it's better to return null 
                // and let the controller decide what to do (e.g., return a 404 Not Found).
                return null; 
            }

            // Map the Customer entity to a CustomerDto to send it back.
            var customerDto = new CustomerDto
            {
                CustomerID = customer.CustomerID,
                Name = customer.Name,
                CustomerAddress = customer.CustomerAddress,
                Phone = customer.Phone,
                UserName = customer.UserName,
                DateSignUp = customer.DateSignUp,
                CardNumber = customer.CardNumber
            };

            return customerDto; // RETURN the DTO
        }
    }
}