using MediatR;
using Microsoft.EntityFrameworkCore;
using RetailStoreApp.Application.Models;
using RetailStoreApp.Application.Interfaces;
using RetailStoreApp.Application.Queries;

namespace RetailStoreApp.Application.Handlers;

public class GetClientCategoryStatisticsQueryHandler : IRequestHandler<GetClientCategoryStatisticsQuery, List<CategoryStatisticModel>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetClientCategoryStatisticsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<CategoryStatisticModel>> Handle(GetClientCategoryStatisticsQuery request, CancellationToken cancellationToken)
    {
        var categoryStatistics = await _unitOfWork.Purchases
            .Query()
            .Where(p => p.ClientId == request.ClientId)
            .SelectMany(p => p.PurchaseItems)
            .GroupBy(pi => pi.Product.Category)
            .Select(g => new CategoryStatisticModel
            {
                Category = g.Key,
                TotalQuantity = g.Sum(pi => pi.Quantity)
            })
            .ToListAsync(cancellationToken);

        return categoryStatistics;
    }
}
