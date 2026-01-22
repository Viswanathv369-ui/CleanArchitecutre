using MediatR;
using MyApp.Core.Interfaces;
using MyApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Queries
{
    public record GetUsersDataQuery():IRequest<UsersData>;
    public class GetUsersDataQueryHandler(IExternalUserRepository externalUserRepository) 
        : IRequestHandler<GetUsersDataQuery, UsersData>
    {
        public async Task<UsersData> Handle(GetUsersDataQuery request, CancellationToken cancellationToken)
        {
            return await externalUserRepository.GetExternalUsersAsync();
        }
    
    }
}
