using System.Net.Http.Headers;
using System.Text.Json;
using LibraryService.DTOs; 
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace LibraryService.Services
{
    public class UserServiceClient : IUserServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _userServiceUrl;
        private readonly IHttpContextAccessor _contextAccessor;

        public UserServiceClient(
            HttpClient httpClient,
            IConfiguration configuration,
            IHttpContextAccessor contextAccessor)
        {
            _httpClient = httpClient;
            _userServiceUrl = configuration["UserServiceUrl"]!;
            _contextAccessor = contextAccessor;
        }

        public async Task<string> GetUserRoleAsync(Guid userId)
        {
            var authHeader = _contextAccessor.HttpContext?.Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            var response = await _httpClient.GetAsync($"{_userServiceUrl}/api/auth/profile");

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Failed to fetch user role: {response.StatusCode}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var userDto = JsonSerializer.Deserialize<UserDto>(
                content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return userDto?.Role ?? "User"; 
        }
    }
}