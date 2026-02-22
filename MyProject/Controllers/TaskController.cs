using Microsoft.AspNetCore.Mvc;
using MyAwesomeApp.Services;

namespace MyAwesomeApp.Controllers;

[ApiController]
[Route("[controller]")]
public class TaskController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly IMyCustomService _myService;
    private readonly ILogger<TaskController> _logger;

    public TaskController(IConfiguration config, IMyCustomService myService, ILogger<TaskController> logger)
    {
        _config = config;     // Requirement 2
        _myService = myService; // Requirement 4
        _logger = logger;     // Requirement 5
    }

    [HttpGet]
    public IActionResult Get()
    {
        // Task 2: Read config
        var appName = _config["MySettings:AppName"];

        // Task 5: Use ILogger
        _logger.LogInformation("Controller action executed for {AppName}", appName);

        // Task 4: Use the injected service
        var serviceMsg = _myService.GetMessage();

        return Ok(new {
            AppNameFromConfig = appName,
            ServiceResult = serviceMsg
        });
    }
}