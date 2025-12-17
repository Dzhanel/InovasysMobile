using InovasysMobile.Interfaces;
using InovasysMobile.Models;
using System.Net.Http;
using System.Net.Http.Json;

namespace InovasysMobile.Services
{
    public class UserService(HttpClient _httpClient) : IUserService
    {
        private readonly HttpClient httpClient = _httpClient;
        private const string apiUrl = "https://10.0.2.2:7123/api/users";

        public async Task<List<UserModel>> GetAllAsync()
        {
            var users = await httpClient.GetFromJsonAsync<List<UserModel>>(apiUrl);
            return users ?? new List<UserModel>();
        }
    }
}
