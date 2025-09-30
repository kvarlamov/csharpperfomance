using System.Threading.Tasks;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using SourceGeneratorsExapmle.DomainServices.Queries;

namespace SourceGeneratorsExapmle.Presentation.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly IMediator _mediator;

    public WeatherForecastController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet(Name = "GetWeatherForecast")]
    public async Task<IActionResult> Get()
    {
        GetForecastsResponse result = await _mediator.Send(new GetForecastsQueryInternal());
        return Ok(result.Forecasts);
    }
}