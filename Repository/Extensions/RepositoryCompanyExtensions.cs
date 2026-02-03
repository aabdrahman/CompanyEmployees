using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Extensions;

public static class RepositoryCompanyExtensions
{
    public static IQueryable<Company> FilterCountry(this IQueryable<Company> companies, string countrySearchTerm)
    {
        if(string.IsNullOrWhiteSpace(countrySearchTerm))
        {
            return companies;
        }

        countrySearchTerm.Trim().ToLower();

        return companies.Where(c => c.Country.ToLower().Contains(countrySearchTerm));
    }

    public static IQueryable<Company> SearchByName(this IQueryable<Company> companies, string searchNameTerm)
    {
        if(string.IsNullOrWhiteSpace(searchNameTerm))
        {
            return companies;
        }

        searchNameTerm.Trim().ToLower();

        return companies.Where(c => c.Name.ToLower().Contains(searchNameTerm));
    }

}
