using Shared.DataTransferObjects;
using Shared.RequestParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts;

public interface IEmployeeService
{
    Task<(IEnumerable<EmployeeDto> employees, MetaData metaData)> GetEmployeesAsync(Guid CompanyId, EmployeeRequestParameters employeeRequestParameters, bool trackChanges);
    Task<EmployeeDto> GetEmployeeByIdAsync(Guid companyId, Guid employeeId, bool trackChanges);
    Task<EmployeeDto> AddNewEmployeeAsync(Guid companyId, EmployeeForCreationDto employee, bool trackChanges);
    Task<IEnumerable<EmployeeDto>> GetEmployeesCollectionAsync(Guid companyId, IEnumerable<Guid> employeeIds, bool trackChanges);
    Task<(IEnumerable<EmployeeDto> employees, string employeeIds)> CreateCompanyEmployeeCollectionAsync(Guid companyId, IEnumerable<EmployeeForCreationDto> employeesToCreate, bool trackChanges);
    Task DeleteEmployeeAsync(Guid companyId, Guid employeeId, bool trackChanges);
    Task UpdateEmployeeForCompanyAsync(Guid companyId, Guid employeeId, EmployeeForUpdateDto updatedEmployee, bool empTrackChanges, bool compTrackChanges);
}
