using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/aqi")]
public class AQIController : ControllerBase
{
    private readonly AQIModelService _service;

    public AQIController(AQIModelService service)
    {
        _service = service;
    }

    [HttpPost("predict")]
    public IActionResult Predict(AQIRequest request)
    {
        var input = new AQIData
        {
            PM25 = request.PM25,
            PM10 = request.PM10,
            NO2 = request.NO2,
            CO = request.CO
        };

        var aqi = _service.Predict(input);

        var response = BuildResponse(aqi);
        return Ok(response);
    }

    private AQIResponse BuildResponse(float aqi)
    {
        if (aqi <= 50)
        {
            return new AQIResponse
            {
                AQI = aqi,
                Category = "Good",
                HealthAdvice = "Safe for outdoor activities.",
                Alert = null
            };
        }
        else if (aqi <= 100)
        {
            return new AQIResponse
            {
                AQI = aqi,
                Category = "Moderate",
                HealthAdvice = "Sensitive groups should be cautious.",
                Alert = "Low"
            };
        }
        else if (aqi <= 200)
        {
            return new AQIResponse
            {
                AQI = aqi,
                Category = "Poor",
                HealthAdvice = "Unhealthy for sensitive individuals.",
                Alert = "Medium"
            };
        }
        else
        {
            return new AQIResponse
            {
                AQI = aqi,
                Category = "Severe",
                HealthAdvice = "Health warning for everyone.",
                Alert = "HIGH ⚠️"
            };
        }
    }
}
