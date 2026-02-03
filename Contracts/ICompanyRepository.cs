using Entities.Models;
using Shared.RequestParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts;

public interface ICompanyRepository
{
    Task<PagedList<Company>> GetAllCompaniesAsync(CompanyRequestParameters companyRequestParameters, bool trackChanges);
    Task<Company> GetCompanyAsync(Guid Id, bool trackChanges);
    void CreateCompany(Company company);
    Task<IEnumerable<Company>> GetCompaniesCollectionAsync(IEnumerable<Guid> Ids, bool trackChanges);
    void DeleteCompany(Company company);
}
