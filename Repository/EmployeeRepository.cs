using Contracts;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repository.Extensions;
using Shared.RequestParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository;

public class EmployeeRepository : RepositoryBase<Employee>, IEmployeeRepository
{
    public EmployeeRepository(RepositoryContext repositoryContext) : base(repositoryContext)
    {

    }

    public void AddEmployee(Guid companyId, Employee employeeToCreate)
    {
        employeeToCreate.CompanyId = companyId;
        Create(employeeToCreate);
    }

    public void DeleteEmployee(Employee employee)
    {
        Delete(employee);
    }

    public async Task<Employee> GetEmployeeAsync(Guid companyId, Guid employeeId, bool trackChanges)
    {
        return await FindByCondition(e => e.Id.Equals(employeeId) && e.CompanyId.Equals(companyId), trackChanges).SingleOrDefaultAsync()!;
    }

    public async Task<IEnumerable<Employee>> GetEmployeeCollectionAsync(Guid companyId, IEnumerable<Guid> employeeIds, bool trackChanges)
    {
        var employeeCollection = await FindByCondition(e => employeeIds.Contains(e.Id) && e.CompanyId.Equals(companyId), trackChanges).ToListAsync();

        return employeeCollection;
    }

    public async Task<PagedList<Employee>> GetEmployeesAsync(Guid CompanyId, EmployeeRequestParameters employeeRequestParameters,  bool trackChanges)
    {
        //var employees = await FindByCondition(e => e.CompanyId.Equals(CompanyId)
        //                                            && (e.Age >= employeeRequestParameters.minAge && e.Age <= employeeRequestParameters.maxAge), trackChanges).OrderBy(e => e.Name)
        //                //.Skip((employeeRequestParameters.pageNumber - 1) * employeeRequestParameters.pageSize)
        //                //.Take(employeeRequestParameters.pageSize)
        //                .ToListAsync();

        var employees = await FindByCondition(e => e.CompanyId.Equals(CompanyId), trackChanges)
                                .FilterEmployees(employeeRequestParameters.minAge, employeeRequestParameters.maxAge)
                                .SearchEmployee(employeeRequestParameters.searchName!)
                                .Sort(employeeRequestParameters.orderBy!)
                                //.OrderBy(e => e.Name)
                                .ToListAsync();

        //var count = await FindByCondition(e => e.CompanyId.Equals(CompanyId) && (e.Age >= employeeRequestParameters.minAge && e.Age <= employeeRequestParameters.maxAge), trackChanges).CountAsync();

        return PagedList<Employee>.ToPagedList(employees, employees.Count(), employeeRequestParameters.pageNumber, employeeRequestParameters.pageSize);
    }
}
