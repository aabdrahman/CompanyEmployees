using CompanyEmployees.Presentation.ActionFilters;
using CompanyEmployees.Presentation.ModelBinders;
using Microsoft.AspNetCore.Mvc;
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

[Route("api/companies/{companyId}/employees")]
[ApiController]
public class EmployeeController : ControllerBase
{
    private readonly IServiceManager _serviceManager;

    public EmployeeController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    [HttpGet]
    [HttpHead]
    public async Task<IActionResult> GetEmployeesForCompany(Guid companyId, [FromQuery] EmployeeRequestParameters employeeRequestParameters)
    {
        var employees = await _serviceManager.EmployeeService.GetEmployeesAsync(companyId, employeeRequestParameters, trackChanges: false);

        Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(employees.metaData));

        return Ok(employees.employees);
    }

    [HttpGet("{employeeId:guid}", Name = "GetEmployeeById")]
    public async Task<IActionResult> GetEmployeeById(Guid companyId, Guid employeeId)
    {
        var employee = await _serviceManager.EmployeeService.GetEmployeeByIdAsync(companyId, employeeId, trackChanges: false);
        return Ok(employee);
    }

    [HttpPost]
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    public async Task<IActionResult> CreateEmployee(Guid companyId, [FromBody] EmployeeForCreationDto employeeForCreation)
    {
        //if (employeeForCreation == null)
        //{
        //    return BadRequest("Employee for creation object is null.");
        //}

        //if (!ModelState.IsValid)
        //{
        //    return UnprocessableEntity(ModelState);
        //}

        var employee = await _serviceManager.EmployeeService.AddNewEmployeeAsync(companyId, employeeForCreation, trackChanges: false);

        return CreatedAtRoute("GetEmployeeById", new {/*companyId = companyId,*/companyId, employeeId = employee.Id}, employee);
    }

    [HttpGet("collection/({employeeIds})", Name = "EmployeeCollection")]
    public async Task<IActionResult> GetEmployeeCollection(Guid companyId, [ModelBinder(typeof(ArrayModelBinder))]IEnumerable<Guid> employeeIds)
    {
        var result = await _serviceManager.EmployeeService.GetEmployeesCollectionAsync(companyId, employeeIds, trackChanges: false);

        return Ok(result);
    }

    [HttpPost("collection")]
    public async Task<IActionResult> CreateEmployeeCollection(Guid companyId, [FromBody] IEnumerable<EmployeeForCreationDto> employeesForCreation)
    {
        var result = await _serviceManager.EmployeeService.CreateCompanyEmployeeCollectionAsync(companyId, employeesForCreation, trackChanges:false);

        return CreatedAtRoute("EmployeeCollection", new { companyId, result.employeeIds }, result.employees);
    }

    [HttpDelete("{employeeId:guid}")]
    public async Task<IActionResult> DeleteEmployee(Guid companyId, Guid employeeId)
    {
        await _serviceManager.EmployeeService.DeleteEmployeeAsync(companyId, employeeId, trackChanges:true);

        return NoContent();
    }

    [HttpPut("{employeeId:guid}")]
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    public async Task<IActionResult> UpdateEmployee(Guid companyId, Guid employeeId, [FromBody] EmployeeForUpdateDto employeeForUpdate)
    {
        await _serviceManager.EmployeeService.UpdateEmployeeForCompanyAsync(companyId, employeeId,employeeForUpdate, empTrackChanges: true, compTrackChanges: false);

        return NoContent();
    }
}
