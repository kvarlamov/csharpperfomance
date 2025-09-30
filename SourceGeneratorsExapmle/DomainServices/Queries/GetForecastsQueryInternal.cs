using Mediator;

namespace SourceGeneratorsExapmle.DomainServices.Queries;

public sealed record GetForecastsQueryInternal : IRequest<GetForecastsResponse>;