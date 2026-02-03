using AutoMapper;
using Contracts;
using Entities.Exceptions;
using Entities.Models;
using Service.Contracts;
using Shared.DataTransferObjects;
using Shared.RequestParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service;

internal sealed class EmployeeService : IEmployeeService
{
    private readonly ILoggerManager _loggerManager;
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;

    public EmployeeService(ILoggerManager loggerManager, IRepositoryManager repositoryManager, IMapper mapper)
    {
        _loggerManager = loggerManager;
        _repositoryManager = repositoryManager;
        _mapper = mapper;
    }

    public async Task<EmployeeDto> AddNewEmployeeAsync(Guid companyId, EmployeeForCreationDto employee, bool trackChanges)
    {
        //var company = await _repositoryManager.CompanyRepository.GetCompanyAsync(companyId, trackChanges);
        await CheckCompanyExists(companyId, trackChanges);

        //if (company == null)
        //{
        //    throw new CompanyNotFoundException(companyId);
        //}

        var employeeToCreate = _mapper.Map<Employee>(employee);
        //employeeToCreate.CompanyId = companyId;

        _repositoryManager.EmployeeRepository.AddEmployee(companyId, employeeToCreate);
        await _repositoryManager.SaveAsync();

        var employeeDto = _mapper.Map<EmployeeDto>(employeeToCreate);

        return employeeDto;

    }

    public async Task<(IEnumerable<EmployeeDto> employees, string employeeIds)> CreateCompanyEmployeeCollectionAsync(Guid companyId, IEnumerable<EmployeeForCreationDto> employeesToCreate, bool trackChanges)
    {
        if (employeesToCreate == null)
        {
            throw new EmployeeCollectionBadRequest();
        }

        await CheckCompanyExists(companyId, trackChanges);

        //var company = await _repositoryManager.CompanyRepository.GetCompanyAsync(companyId, trackChanges);

        //if(company == null)
        //{
        //    throw new CompanyNotFoundException(companyId);
        //}

        var employeeForCreation = _mapper.Map<IEnumerable<Employee>>(employeesToCreate);

        foreach(var employee in employeeForCreation)
        {
            _repositoryManager.EmployeeRepository.AddEmployee(companyId, employee);
        }

        await _repositoryManager.SaveAsync();

        var createdEmployees = _mapper.Map<IEnumerable<EmployeeDto>>(employeeForCreation);

        var empIds = string.Join(',', employeeForCreation.Select(e => e.Id));

        return (employees: createdEmployees, employeeIds: empIds);
    }

    public async Task DeleteEmployeeAsync(Guid companyId, Guid employeeId, bool trackChanges)
    {
        //var employee = await _repositoryManager.EmployeeRepository.GetEmployeeAsync(companyId, employeeId, trackChanges);

        var employee = await CheckEmployeeExistForCompany(companyId, employeeId, trackChanges);

        //if (employee == null)
        //{
        //    throw new EmployeeNotFoundException(companyId);
        //}

        _repositoryManager.EmployeeRepository.DeleteEmployee(employee);
        await _repositoryManager.SaveAsync();
    }

    public async Task<EmployeeDto> GetEmployeeByIdAsync(Guid companyId, Guid employeeId, bool trackChanges)
    {
        //var company = await _repositoryManager.CompanyRepository.GetCompanyAsync(companyId, trackChanges);

        await CheckCompanyExists(companyId, trackChanges);

        //if (company == null)
        //{
        //    throw new CompanyNotFoundException(companyId);
        //}

        //var employee = await _repositoryManager.EmployeeRepository.GetEmployeeAsync(companyId, employeeId, trackChanges);

        var employee = await CheckEmployeeExistForCompany(employeeId, companyId, trackChanges);

        //if (employee == null)
        //{
        //    throw new EmployeeNotFoundException(employeeId);
        //}

        var employeeDto = _mapper.Map<EmployeeDto>(employee);

        return employeeDto;
    }

    public async Task<(IEnumerable<EmployeeDto> employees, MetaData metaData)> GetEmployeesAsync(Guid CompanyId, EmployeeRequestParameters employeeRequestParameters, bool trackChanges)
    {
        //var company = await _repositoryManager.CompanyRepository.GetCompanyAsync(CompanyId, trackChanges);

        if(!employeeRequestParameters.isValidAgeRange)
        {
            throw new MaxAgeRangeBadRequestException(employeeRequestParameters.maxAge, employeeRequestParameters.minAge);
        }

        await CheckCompanyExists(CompanyId, trackChanges);

        //if(company == null)
        //{
        //    throw new CompanyNotFoundException(CompanyId);
        //}

        var employeesToPagedList = await _repositoryManager.EmployeeRepository.GetEmployeesAsync(CompanyId, employeeRequestParameters, trackChanges);

        var employeesDto = _mapper.Map<IEnumerable<EmployeeDto>>(employeesToPagedList);

        return (employees: employeesDto, metaData: employeesToPagedList.MetaData);
    }

    public async Task<IEnumerable<EmployeeDto>> GetEmployeesCollectionAsync(Guid companyId, IEnumerable<Guid> employeeIds, bool trackChanges)
    {
        if (employeeIds is null)
        {
            throw new IdParameterBadRequestException();
        }

        //var company = await _repositoryManager.CompanyRepository.GetCompanyAsync(companyId, trackChanges);

        await CheckCompanyExists(companyId, trackChanges);

        //if (company == null)
        //{
        //    throw new CompanyNotFoundException(companyId);
        //}

        var employeesCollection = await _repositoryManager.EmployeeRepository.GetEmployeeCollectionAsync(companyId, employeeIds, trackChanges);

        if(employeesCollection.Count() != employeeIds.Count())
        {
            throw new EmployeeCollectionBadRequest();
        }

        var employeeCllectionToReturn = _mapper.Map<IEnumerable<EmployeeDto>>(employeesCollection);

        return employeeCllectionToReturn;

    }

    public async Task UpdateEmployeeForCompanyAsync(Guid companyId, Guid employeeId, EmployeeForUpdateDto updatedEmployee, bool empTrackChanges, bool compTrackChanges)
    {
        //var company = _repositoryManager.CompanyRepository.GetCompanyAsync(companyId, compTrackChanges);

        await CheckCompanyExists(companyId, compTrackChanges);

        //if(company is null)
        //{
        //    throw new CompanyNotFoundException(companyId);
        //}

        //var employee = await _repositoryManager.EmployeeRepository.GetEmployeeAsync(companyId, employeeId, empTrackChanges);

        var employee = await CheckEmployeeExistForCompany(employeeId, companyId, empTrackChanges);

        //if(employee is null)
        //{
        //    throw new EmployeeNotFoundException(companyId);
        //}

        _mapper.Map(updatedEmployee, employee);
        await _repositoryManager.SaveAsync();
    }

    private async Task CheckCompanyExists(Guid companyId, bool trackChanges)
    {
        var company = await _repositoryManager.CompanyRepository.GetCompanyAsync(companyId, trackChanges);

        if (company is null)
            throw new CompanyNotFoundException(companyId);
    }

    private async Task<Employee> CheckEmployeeExistForCompany(Guid employeeId, Guid companyId, bool trackChanges)
    {
        var employee = await _repositoryManager.EmployeeRepository.GetEmployeeAsync(companyId, employeeId, trackChanges);

        if(employee is null)
        {
            throw new EmployeeNotFoundException(employeeId);
        }

        return employee;
    }
}
