using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GenericPhonebookApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HelloWorldController : ControllerBase
{
    [HttpGet]
    [Route("api/hello/{id}")]
    public IActionResult Get()
    {
        return Ok("Hello World!");
    }

    [HttpGet]
    [Route("/api/greet/{name}")]
    public IActionResult Greet(string name)
    {
        return Ok("Hello " + name);
    }

    [HttpGet]
    [Route("/api/greet/{age}/{name}")]
    public IActionResult GreetWithAge(string name, int age)
    {
        return Ok("Hello " + name + " aged " + age);
    }
}
