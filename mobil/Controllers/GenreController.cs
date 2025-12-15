using Microsoft.AspNetCore.Mvc;
using mobil.Clients;
using mobil.Dto;
using mobil.Entities;
using mobil.Extensions;
using mobil.Request;
using mobil.Response;
using mobil.Services;

namespace mobil.Controllers;

[ApiController]
[Route("[controller]")]
public class GenreController : ControllerBase
{
    private readonly GenreService _service;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GenreController(GenreService service, IHttpContextAccessor httpContextAccessor)
    {
        _service = service;
        _httpContextAccessor = httpContextAccessor;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<GenreDto>>> GetGenres()
    {
        string lang = _httpContextAccessor.GetRequestLanguage();
        var response = await _service.GetGenres(lang);
        return Ok(response);
    }
}