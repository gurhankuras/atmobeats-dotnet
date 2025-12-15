using System.Text.Json;
using mobil.Dto;

namespace mobil.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

[ApiController]
[Route(".well-known")]
public class AppleAppSiteAssociationController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AppleAppSiteAssociationController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet("apple-app-site-association")]
    [Produces("application/json")]
    public IActionResult Get()
    {        
        var aasa = _configuration
            .GetSection("AppleAppSiteAssociation")
            .Get<AasaRoot>();

        return Ok(aasa);
    }
}
