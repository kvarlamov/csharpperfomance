using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using SourceGeneratorsExapmle.Domain;

namespace SourceGeneratorsExapmle.DomainServices.Queries;

internal sealed class GetForecastsQueryInternalHandler : IRequestHandler<GetForecastsQueryInternal, GetForecastsResponse>
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    
    public ValueTask<GetForecastsResponse> Handle(GetForecastsQueryInternal request, CancellationToken cancellationToken)
    {
        GetForecastsResponse response = new GetForecastsResponse(Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                {
                    Date = DateTime.Now.AddDays(index),
                    TemperatureC = Random.Shared.Next(-20, 55),
                    Summary = Summaries[Random.Shared.Next(Summaries.Length)]
                })
            .ToArray());
        
        return ValueTask.FromResult(response);
    }
}