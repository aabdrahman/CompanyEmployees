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

internal sealed class CompanyService : ICompanyService
{
    private readonly ILoggerManager _loggerManager;
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;

    public CompanyService(ILoggerManager loggerManager, IRepositoryManager repositoryManager, IMapper mapper)
    {
        _loggerManager = loggerManager;
        _repositoryManager = repositoryManager;
        _mapper = mapper;
    }

    public async Task<CompanyDto> CreateCompanyAsync(CompanyForCreationDto companyForCreation)
    {
        var company = _mapper.Map<Company>(companyForCreation);

        _repositoryManager.CompanyRepository.CreateCompany(company);
        await _repositoryManager.SaveAsync();

        var createdCompany = _mapper.Map<CompanyDto>(company);

        return createdCompany;
    }

    public async Task<(IEnumerable<CompanyDto> companies, string Ids)> CreateCompanyCollectionAsync(IEnumerable<CompanyForCreationDto> companyCollection)
    {
        if(companyCollection is null)
        {
            throw new CompanyCollectionBadRequest();
        }

        var companiesCollection = _mapper.Map<IEnumerable<Company>>(companyCollection);

        foreach(var companyToCreate in companiesCollection)
        {
            _repositoryManager.CompanyRepository.CreateCompany(companyToCreate);
        }

        await _repositoryManager.SaveAsync();

        var companiesToReturn = _mapper.Map<IEnumerable<CompanyDto>>(companiesCollection);

        var ids = string.Join(',', companiesToReturn.Select(c => c.Id));

        return (companies: companiesToReturn, Ids: ids);
    }

    public async Task DeleteCompanyAsync(Guid companyId, bool trackChanges)
    {
        //var company = await _repositoryManager.CompanyRepository.GetCompanyAsync(companyId, trackChanges);

        var company = await CheckCompanyExists(companyId, trackChanges);

        if(company is null)
        {
            throw new CompanyNotFoundException(companyId);
        }

        _repositoryManager.CompanyRepository.DeleteCompany(company);
        await _repositoryManager.SaveAsync();
    }

    public async Task<(IEnumerable<CompanyDto> companies, MetaData metaData)> GetAllCompaniesAsync(CompanyRequestParameters companyRequestParameters, bool trackChanges)
    {
        var companies = await _repositoryManager.CompanyRepository.GetAllCompaniesAsync(companyRequestParameters, trackChanges);

        var companiesDto = _mapper.Map<IEnumerable<CompanyDto>>(companies);

        return (companies: companiesDto, metaData: companies.MetaData);

    }

    public async Task<IEnumerable<CompanyDto>> GetCompaniesCollectionAsync(IEnumerable<Guid> Ids, bool trackChanges)
    {
        if(Ids is null)
        {
            throw new IdParameterBadRequestException();
        }


        var companies = await _repositoryManager.CompanyRepository.GetCompaniesCollectionAsync(Ids, trackChanges);

        if(companies.Count() != Ids.Count())
        {
            throw new CollectionByIdsBadRequestException();
        }

        var companiesDto = _mapper.Map<IEnumerable<CompanyDto>>(companies);

        return companiesDto;
    }

    public async Task<CompanyDto> GetCompanyByIdAsync(Guid Id, bool trackChanges)
    {
        //var company = await _repositoryManager.CompanyRepository.GetCompanyAsync(Id, trackChanges);

        var company = await CheckCompanyExists(Id, trackChanges);

        if(company is null)
        {
            throw new CompanyNotFoundException(Id);
        }

        return _mapper.Map<CompanyDto>(company);
    }

    public async Task UpdateCompanyAsync(Guid companyId, CompanyToUpdateDto companyToUpdate, bool trackChanges)
    {
        //var company = await _repositoryManager.CompanyRepository.GetCompanyAsync(companyId, trackChanges);

        var company = await CheckCompanyExists(companyId, trackChanges);

        if(company is null)
        {
            throw new CompanyNotFoundException(companyId);
        }

        _mapper.Map(companyToUpdate, company);
        await _repositoryManager.SaveAsync();
    }


    private async Task<Company> CheckCompanyExists(Guid Id, bool trackChanges)
    {
        var company = await _repositoryManager.CompanyRepository.GetCompanyAsync(Id, trackChanges);

        return company is null ? throw new CompanyNotFoundException(Id) : company;
    }
}
