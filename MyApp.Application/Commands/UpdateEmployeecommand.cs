using MediatR;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Commands
{
    public record  UpdateEmployeecommand(Guid EmployeeId, EmployeeEntity Employee):IRequest<EmployeeEntity>;
    public class UpdateEmployeecommandHandler(IEmployeeRepository employeeRepository): 
        IRequestHandler<UpdateEmployeecommand, EmployeeEntity>
    {
        public async Task<EmployeeEntity> Handle(UpdateEmployeecommand request, CancellationToken cancellationToken)
        {
            var updatedEmployee = await employeeRepository.UpdateEmployeeAsync(request.EmployeeId, request.Employee);
            return updatedEmployee;
        }
    }
}
