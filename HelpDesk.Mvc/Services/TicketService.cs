using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using HelpDesk.Mvc.Models;
using Microsoft.Extensions.Configuration;

namespace HelpDesk.Mvc.Services
{
    public class TicketService
    {
        private readonly HttpClient _httpClient;

        public TicketService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            var baseUrl = configuration["WebApiBaseUrl"] ?? "http://localhost:5000/";
            _httpClient.BaseAddress = new System.Uri(baseUrl);
        }

        public async Task<List<Ticket>> GetAllTicketsAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<List<Ticket>>("api/Ticket/All");
            return response ?? new List<Ticket>();
        }

        public async Task<Ticket?> GetTicketByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Ticket>($"api/Ticket/{id}");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<int> CreateTicketAsync(Ticket ticket)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Ticket", ticket);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<int>();
        }

        public async Task UpdateTicketAsync(int id, Ticket ticket)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Ticket/{id}", ticket);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteTicketAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Ticket/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<Ticket>> GetTicketsByStatusAsync(string status)
        {
            var response = await _httpClient.GetFromJsonAsync<List<Ticket>>($"api/Ticket/Status/{status}");
            return response ?? new List<Ticket>();
        }
    }
}
