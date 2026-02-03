using CompanyEmployees.Presentation.ActionFilters;
using CompanyEmployees.Presentation.ModelBinders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Service.Contracts;
using Shared.DataTransferObjects;
using Shared.RequestParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CompanyEmployees.Presentation.Controllers;

[Route("api/companies")]
//[ServiceFilter(typeof(ValidationFilterAttribute))]
[ApiController]
[ApiExplorerSettings(GroupName = "v1")]
public class CompaniesController : ControllerBase
{
    private readonly IServiceManager _serviceManager;

    public CompaniesController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    [HttpOptions]
    public IActionResult GetOptions()
    {
        
        Response.Headers.Add("Accept", "GET, POST, DELETE, PUT");

        return Ok();
    }


    [HttpGet]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> GetCompanies([FromQuery] CompanyRequestParameters companyRequestParameters)
    {
        //throw new Exception("Test Exception Occurred.");
        var companies = await _serviceManager.CompanyService.GetAllCompaniesAsync(companyRequestParameters, trackChanges: false);

        Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(companies.metaData));

        return Ok(companies.companies);
    }

    //[ResponseCache(Duration = 180)]
    //[ResponseCache(CacheProfileName = "defaultCache")]
    [OutputCache(PolicyName = "defaultOutputCache")]
    [HttpGet("{Id:guid}", Name = "CompanyById")]
    public async Task<IActionResult> GetCompanyById(Guid Id)
    {
        var company = await _serviceManager.CompanyService.GetCompanyByIdAsync(Id, trackChanges: false);

        return Ok(company);
    }

    [HttpPost]
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    public async Task<IActionResult> CreateCompany([FromBody] CompanyForCreationDto company)
    {
        //if(company == null)
        //{
        //    return BadRequest("CompanyForCreationDto object is null");
        //}

        //if(!ModelState.IsValid)
        //{
        //    return UnprocessableEntity(ModelState);
        //}

        var createdCompany = await _serviceManager.CompanyService.CreateCompanyAsync(company);

        return CreatedAtRoute("CompanyById", new { id = createdCompany.Id }, createdCompany);
        
    }

    [HttpGet("collection/({Ids})", Name = "CompanyCollection")]
    public async Task<IActionResult> GetCompanyCollection([ModelBinder(BinderType = typeof(ArrayModelBinder))] IEnumerable<Guid> Ids)
    {
        var companies = await _serviceManager.CompanyService.GetCompaniesCollectionAsync(Ids, trackChanges: false);

        return Ok(companies);
    }

    [HttpPost("collection")]
    public async Task<IActionResult> CreateCompanyCollection([FromBody] IEnumerable<CompanyForCreationDto> companyDtos)
    {
        var result = await _serviceManager.CompanyService.CreateCompanyCollectionAsync(companyDtos);

        return CreatedAtRoute("CompanyCollection", new {result.Ids}, result.companies);
    }

    [HttpDelete("{Id:guid}")]
    public async Task<IActionResult> DeleteCompany(Guid id)
    {
        await _serviceManager.CompanyService.DeleteCompanyAsync(id, trackChanges: true);
        return NoContent();
    }

    [HttpPut("{Id:guid}")]
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    public async Task<IActionResult> UpdateCompany(Guid Id, [FromBody] CompanyToUpdateDto companyToUpdate)
    {
       await _serviceManager.CompanyService.UpdateCompanyAsync(Id, companyToUpdate, trackChanges: true);

        return NoContent();
    }

    /*
    [HttpGet]
    public IActionResult GetEmployeesForCompany(Guid companyId)
    {
        var employees = _serviceManager.EmployeeService.GetEmployees(companyId, trackChanges: false);

        return Ok(employees);
    }
    */
}
