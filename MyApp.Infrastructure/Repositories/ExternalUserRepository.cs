using MyApp.Core.Interfaces;
using MyApp.Core.Models;
using MyApp.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Infrastructure.Repositories
{
    public class ExternalUserRepository (UsersHttpClientService usersHttpClientService) 
        :IExternalUserRepository 
    {
        public async Task<UsersData> GetExternalUsersAsync()
        {
            return await usersHttpClientService.GetData();
        }
    }
}
