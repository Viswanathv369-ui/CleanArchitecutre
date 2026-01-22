using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Commands;
using MyApp.Application.Queries;
using MyApp.Core.Entities;

namespace MyApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExternalUserController(IMediator mediator) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> GetUsersData()
        {
            var result = await mediator.Send(new GetUsersDataQuery());
            return Ok(result);
        }

    }
}
