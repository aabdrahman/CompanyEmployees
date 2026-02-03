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

public class CompanyRepository : RepositoryBase<Company>, ICompanyRepository
{
    public CompanyRepository(RepositoryContext repositoryContext) : base(repositoryContext)
    {
        
    }

    public void CreateCompany(Company company)
    {
        Create(company);
    }

    public void DeleteCompany(Company company)
    {
        Delete(company);
    }

    public async Task<PagedList<Company>> GetAllCompaniesAsync(CompanyRequestParameters companyRequestParameters, bool trackChanges)
    {
        //var result = await FindAll(trackChanges).OrderBy(c => c.Name).ToListAsync();

        //var result = await FindByCondition(c => c.Country!.Contains(companyRequestParameters.filterCountry), trackChanges).OrderBy(c => c.Name).ToListAsync();

        var result = await FindAll(trackChanges)
                            .FilterCountry(companyRequestParameters?.filterCountry)
                            .SearchByName(companyRequestParameters?.filterName)
                            .OrderBy(c => c.Name)
                            .ToListAsync();

        return PagedList<Company>.ToPagedList(result, result.Count, companyRequestParameters.pageNumber, companyRequestParameters.pageSize);
    }

    public async Task<IEnumerable<Company>> GetCompaniesCollectionAsync(IEnumerable<Guid> Ids, bool trackChanges)
    {
        var companies = await FindByCondition(c => Ids.Contains(c.Id), trackChanges).ToListAsync();

        return companies;
    }

    public async Task<Company> GetCompanyAsync(Guid Id, bool trackChanges)
    {
        return await FindByCondition(c => c.Id.Equals(Id), trackChanges).SingleOrDefaultAsync()!;
    }
}
