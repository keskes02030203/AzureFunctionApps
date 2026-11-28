using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace MongoConnectHttp;

public class MongoHttp
{
    private readonly ILogger<MongoHttp> _logger;

    public MongoHttp(ILogger<MongoHttp> logger)
    {
        _logger = logger;
    }

    [Function("MongoHttp")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("Hello World Simple Http Trigger Function App");
        return new OkObjectResult("Welcome to Azure Functions!");
    }
}