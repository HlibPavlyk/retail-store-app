using MediatR;
using RetailStoreApp.Application.Models;

namespace RetailStoreApp.Application.Queries;

public record GetBirthdayClientsQuery(DateTime Date) : IRequest<List<ClientModel>>;
