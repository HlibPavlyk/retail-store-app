using MediatR;
using Microsoft.EntityFrameworkCore;
using RetailStoreApp.Application.Models;
using RetailStoreApp.Application.Interfaces;
using RetailStoreApp.Application.Queries;

namespace RetailStoreApp.Application.Handlers;

public class GetBirthdayClientsQueryHandler : IRequestHandler<GetBirthdayClientsQuery, List<ClientModel>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetBirthdayClientsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ClientModel>> Handle(GetBirthdayClientsQuery request, CancellationToken cancellationToken)
    {
        var clients = await _unitOfWork.Clients
            .Query()
            .Where(c => c.DateOfBirth.Month == request.Date.Month && c.DateOfBirth.Day == request.Date.Day)
            .Select(c => new ClientModel
            {
                Id = c.Id,
                FullName = c.FullName
            })
            .ToListAsync(cancellationToken);

        return clients;
    }
}
