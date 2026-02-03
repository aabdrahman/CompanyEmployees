using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;
using Service.Contracts;
using Shared.RequestParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CompanyEmployees.Presentation.Controllers;

[ApiVersion("2.0", Deprecated = true)]
[Route("api/{v:apiversion}/companies")]
//[Route("api/companies")]
[ApiController]
[ApiExplorerSettings(GroupName = "v2")]
public class CompaniesV2Controller : ControllerBase
{
    private readonly IServiceManager _serviceManager;

    public CompaniesV2Controller(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;   
    }

    [HttpGet("output-no-cache")]
    [EnableRateLimiting("specificPolicy")]
    [OutputCache(PolicyName = "defaultOutputCache", NoStore = false)]
    public async Task<IActionResult> GetLogTime()
    {
        var resp = $"Current Server DateTime: {DateTime.Now}, in UTC: {DateTime.UtcNow}, for offset: {DateTimeOffset.Now}, for utc offset: {DateTimeOffset.UtcNow}";
        return Ok(resp);
    }

    [HttpGet("output-by-vary-keys")]
    [OutputCache(PolicyName = "queryStringsConfig")]
    public async Task<IActionResult> GetQueryStrings(string paramA, string paramB)
    {
        return Ok($"{paramA}, {paramB} at: {DateTime.Now}");
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCompanies([FromQuery] CompanyRequestParameters requestParameters)
    {
        var response = await _serviceManager.CompanyService.GetAllCompaniesAsync(requestParameters, trackChanges: false);

        //Response.Headers.Append(JsonSerializer.Serialize(response.metaData));

        Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(response.metaData));

        var companiesV2 = response.companies.Select(x => $"{x.Name} v2");

        return Ok(companiesV2);
    }
}
