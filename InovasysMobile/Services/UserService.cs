using InovasysMobile.Interfaces;
using InovasysMobile.Models;
using InovasysMobile.ViewModels;
using System.Net.Http.Json;

namespace InovasysMobile.Services
{
    public class UserService(HttpClient _httpClient) : IUserService
    {
        private readonly HttpClient httpClient = _httpClient;

        public async Task<List<UserModel>> GetAllAsync()
        {
            var users = await httpClient.GetFromJsonAsync<List<UserModel>>("users");
            return users ?? [];
        }
        public async Task<UserModel?> CreateAsync(CreateUserModel user)
        {
            var response = await httpClient.PostAsJsonAsync("users", user);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<UserModel>();
        }
        public async Task<UserModel> UpdateAsync(int id, UserModel user)
        {
            var response = await httpClient.PutAsJsonAsync($"users/{id}", user);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<UserModel>() ?? user;
        }
    }
}
