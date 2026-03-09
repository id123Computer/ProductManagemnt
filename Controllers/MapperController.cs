using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Models;

[ApiController]
[Route("api/[controller]")]
public class ExampleController : ControllerBase
{
    private readonly IMapper _mapper;
    public ExampleController(IMapper mapper)
    {
        _mapper = mapper;
    }
    [HttpGet]
    public IActionResult Create()
    {
        var source = new User { Username = "John", Password = "Doe" };
        // Mapping to DTO
        var destination = _mapper.Map<UserDTO>(source);
        return Ok(destination);


    }
}