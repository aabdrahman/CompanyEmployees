using Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository;

public class RepositoryManager : IRepositoryManager //This class simplifies access to multiple repositories by acting as a cetralized manager 
{
    private readonly RepositoryContext _repositoryContext; //Central context to provide access to the database
    private readonly Lazy<ICompanyRepository> _companyRepository; //This ensures that an instance of the class is only created when it is accessed the first time
    private readonly Lazy<IEmployeeRepository> _employeeRepository;

    public RepositoryManager(RepositoryContext repositoryContext)
    {
        _repositoryContext = repositoryContext;
        _companyRepository = new Lazy<ICompanyRepository>(() => new CompanyRepository(repositoryContext)); //instantiatung via the constructor
        _employeeRepository = new Lazy<IEmployeeRepository>(() => new EmployeeRepository(repositoryContext));
    }
    public ICompanyRepository CompanyRepository => _companyRepository.Value;

    public IEmployeeRepository EmployeeRepository => _employeeRepository.Value;

    public async Task SaveAsync()
    {
        await _repositoryContext.SaveChangesAsync(); //This is used to persist changes made to the database
    }
}
