using Shared.DataTransferObjects;
using Shared.RequestParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts;

public interface ICompanyService
{
    Task<(IEnumerable<CompanyDto> companies, MetaData metaData)> GetAllCompaniesAsync(CompanyRequestParameters companyRequestParameters, bool trackChanges);
    Task<CompanyDto> GetCompanyByIdAsync(Guid Id, bool trackChanges);
    Task<CompanyDto> CreateCompanyAsync(CompanyForCreationDto companyForCreation);
    Task<IEnumerable<CompanyDto>> GetCompaniesCollectionAsync(IEnumerable<Guid> Ids, bool trackChanges);
    Task<(IEnumerable<CompanyDto> companies, string Ids)> CreateCompanyCollectionAsync(IEnumerable<CompanyForCreationDto> companyCollection);
    Task DeleteCompanyAsync(Guid companyId, bool trackChanges);
    Task UpdateCompanyAsync(Guid companyId, CompanyToUpdateDto companyToUpdate, bool trackChanges);
}
