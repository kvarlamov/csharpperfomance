using System.Collections.Generic;
using SourceGeneratorsExapmle.Domain;

namespace SourceGeneratorsExapmle.DomainServices.Queries;

public sealed record GetForecastsResponse(IEnumerable<WeatherForecast> Forecasts);