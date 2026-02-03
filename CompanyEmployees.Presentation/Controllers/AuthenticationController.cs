using CompanyEmployees.Presentation.ActionFilters;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using Shared.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEmployees.Presentation.Controllers;

[Route("api/authentication")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    private readonly IServiceManager _serviceManager;

    public AuthenticationController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    [HttpPost("addRole")]
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    public async Task<IActionResult> CreateRole([FromBody] RoleForRegistrationDto roleForRegistration)
    {
        var result = await _serviceManager.AuthenticationService.RegisterUserRole(roleForRegistration);

        if(!result.Succeeded)
        {
            foreach (var item in result.Errors)
            {
                ModelState.TryAddModelError(item.Code, item.Description);
            }
            return BadRequest(ModelState);
        }

        return StatusCode(201);
    }

    [HttpPost("registerUser")]
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    public async Task<IActionResult> RegisterUseer([FromBody] userForRegistrationDto userForRegistration)
    {
        var result = await _serviceManager.AuthenticationService.RegisterUser(userForRegistration);

        if(!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.TryAddModelError(error.Code, error.Description);
            }
            return BadRequest(ModelState);
        }

        return StatusCode(201);
    }

    [HttpPost("login")]
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    public async Task<IActionResult> AuthenticateUser([FromBody] UserForAuthenticationDto userForAuthentication)
    {
        var result = await _serviceManager.AuthenticationService.ValidateUser(userForAuthentication);

        if(!result)
        {
            return Unauthorized();
        }

        var tokenDto = await _serviceManager.AuthenticationService.GenerateToken(populateExp: true);
        return Ok(tokenDto);
    }

}
