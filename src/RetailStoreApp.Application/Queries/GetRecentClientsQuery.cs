using MediatR;
using RetailStoreApp.Application.Models;

namespace RetailStoreApp.Application.Queries;

public record GetRecentClientsQuery(int DaysCount) : IRequest<List<RecentClientModel>>;
