using MyApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Infrastructure.Services
{
    public class UsersHttpClientService(HttpClient httpClient)
    {
        public async Task<UsersData> GetData()
        {
            var result = await httpClient.GetFromJsonAsync<UsersData>("https://localhost:44341/Emp/GetAll");

            if (result is null)
            {
                throw new InvalidOperationException("Failed to retrieve UsersData from the API.");
            }
            return result;
        }
    }
}
