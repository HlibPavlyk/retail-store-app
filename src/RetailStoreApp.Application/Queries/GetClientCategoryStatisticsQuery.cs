using MediatR;
using RetailStoreApp.Application.Models;

namespace RetailStoreApp.Application.Queries;

public record GetClientCategoryStatisticsQuery(int ClientId) : IRequest<List<CategoryStatisticModel>>;
