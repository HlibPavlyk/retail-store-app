using MediatR;
using Microsoft.EntityFrameworkCore;
using RetailStoreApp.Application.Models;
using RetailStoreApp.Application.Interfaces;
using RetailStoreApp.Application.Queries;

namespace RetailStoreApp.Application.Handlers;

public class GetRecentClientsQueryHandler : IRequestHandler<GetRecentClientsQuery, List<RecentClientModel>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetRecentClientsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<RecentClientModel>> Handle(GetRecentClientsQuery request, CancellationToken cancellationToken)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-request.DaysCount);

        var recentClients = await _unitOfWork.Clients
            .Query()
            .Where(c => c.Purchases.Any(p => p.PurchaseDate >= cutoffDate))
            .Select(c => new RecentClientModel
            {
                Id = c.Id,
                FullName = c.FullName,
                LastPurchaseDate = c.Purchases
                    .Where(p => p.PurchaseDate >= cutoffDate)
                    .Max(p => p.PurchaseDate)
            })
            .ToListAsync(cancellationToken);

        return recentClients;
    }
}
