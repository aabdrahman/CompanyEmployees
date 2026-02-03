using Entities.Models;
using Repository.Extensions.Utility;
using System.Linq.Dynamic.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Extensions;

public static class RepositoryEmployeeExtensions
{
    public static IQueryable<Employee> FilterEmployees(this IQueryable<Employee> employees, uint minAge, uint maxAge)
    {
        return employees.Where(e => e.Age >= minAge && e.Age <= maxAge);
    }

    public static IQueryable<Employee> SearchEmployee(this IQueryable<Employee> employees, string searchCountry)
    {
        if(string.IsNullOrWhiteSpace(searchCountry))
        {
            return employees;
        }

        var filteringParameterToLower = searchCountry.Trim().ToLower();

        return employees.Where(e => e.Name!.ToLower().Contains(filteringParameterToLower));
    }

    public static IQueryable<Employee> Sort(this IQueryable<Employee> employees, string orderQuery)
    {
        if(string.IsNullOrWhiteSpace(orderQuery))
        {
            return employees.OrderBy(e => e.Name);
        }

        var orderQueryString = OrderQueryBuilder.CreateOrderQuery<Employee>(orderQuery);

        if(string.IsNullOrWhiteSpace(orderQueryString))
        {
            return employees.OrderBy(e => e.Name);
        }

        return employees.OrderBy(orderQueryString);
    }
}
