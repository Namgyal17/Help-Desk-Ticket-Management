using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using HelpDesk.Api.Controllers;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;

namespace HelpDesk.Tests
{
    public class TicketControllerTests
    {
        private readonly Mock<ITicketRepository> _mockRepository;
        private readonly TicketController _controller;

        public TicketControllerTests()
        {
            _mockRepository = new Mock<ITicketRepository>();
            _controller = new TicketController(_mockRepository.Object);
        }

        // 1. GetAllTickets_ReturnsOkResult_WhenTicketsExist
        [Fact]
        public async Task GetAllTickets_ReturnsOkResult_WhenTicketsExist()
        {
            // Arrange
            var testTickets = new List<Ticket>
            {
                new Ticket { Id = 1, Title = "Test 1", Description = "Desc 1", Priority = "Low", Status = "Open", RaisedBy = "User 1", CreatedDate = DateTime.Now },
                new Ticket { Id = 2, Title = "Test 2", Description = "Desc 2", Priority = "High", Status = "Closed", RaisedBy = "User 2", CreatedDate = DateTime.Now }
            };
            _mockRepository.Setup(repo => repo.GetAllTicketsAsync()).ReturnsAsync(testTickets);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedTickets = Assert.IsAssignableFrom<List<Ticket>>(okResult.Value);
            Assert.Equal(2, returnedTickets.Count);
        }

        // 2. GetTicketById_ReturnsOkResult_WhenTicketExists
        [Fact]
        public async Task GetTicketById_ReturnsOkResult_WhenTicketExists()
        {
            // Arrange
            var testTicket = new Ticket { Id = 1, Title = "Test 1", Description = "Desc 1", Priority = "Low", Status = "Open", RaisedBy = "User 1", CreatedDate = DateTime.Now };
            _mockRepository.Setup(repo => repo.GetTicketByIdAsync(1)).ReturnsAsync(testTicket);

            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedTicket = Assert.IsType<Ticket>(okResult.Value);
            Assert.Equal(1, returnedTicket.Id);
        }

        // 3. GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist
        [Fact]
        public async Task GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetTicketByIdAsync(99)).ReturnsAsync((Ticket?)null);

            // Act
            var result = await _controller.GetById(99);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        // 4. CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully
        [Fact]
        public async Task CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully()
        {
            // Arrange
            var testTicket = new Ticket { Title = "New Ticket", Description = "Desc", Priority = "Medium", Status = "Open", RaisedBy = "User" };
            _mockRepository.Setup(repo => repo.CreateTicketAsync(testTicket)).ReturnsAsync(5);

            // Act
            var result = await _controller.Create(testTicket);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var createdId = Assert.IsType<int>(okResult.Value);
            Assert.Equal(5, createdId);
        }

        // 5. CreateTicket_ReturnsBadRequest_WhenTicketIsNull
        [Fact]
        public async Task CreateTicket_ReturnsBadRequest_WhenTicketIsNull()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        // 6. GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist
        [Fact]
        public async Task GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist()
        {
            // Arrange
            var testTickets = new List<Ticket>
            {
                new Ticket { Id = 1, Title = "Open Ticket 1", Status = "Open" },
                new Ticket { Id = 2, Title = "Open Ticket 2", Status = "Open" }
            };
            _mockRepository.Setup(repo => repo.GetTicketsByStatusAsync("Open")).ReturnsAsync(testTickets);

            // Act
            var result = await _controller.GetByStatus("Open");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedTickets = Assert.IsAssignableFrom<List<Ticket>>(okResult.Value);
            Assert.Equal(2, returnedTickets.Count);
        }
    }
}
