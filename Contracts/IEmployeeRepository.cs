using Entities.Models;
using Shared.RequestParameters;

//using Shared.RequestParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts;

public interface IEmployeeRepository
{
    Task<PagedList<Employee>> GetEmployeesAsync(Guid CompanyId, EmployeeRequestParameters employeeRequestParameters, bool trackChanges);
    Task<Employee> GetEmployeeAsync(Guid companyId, Guid employeeId, bool trackChanges);
    void AddEmployee(Guid companyId, Employee employeeToCreate);
    Task<IEnumerable<Employee>> GetEmployeeCollectionAsync(Guid companyId, IEnumerable<Guid> employeeIds, bool trackChanges);
    void DeleteEmployee(Employee employee);
  
}
