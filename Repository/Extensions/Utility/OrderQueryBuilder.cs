using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Extensions.Utility;

public static class OrderQueryBuilder
{
    public static string CreateOrderQuery<T>(string orderQueryBuilderString)
    {
        var orderParams = orderQueryBuilderString.Trim().Split(',');
        var propertyTypeInfos = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);

        var orderQueryBuilder = new StringBuilder();

        foreach (var item in orderParams)
        {
            if(string.IsNullOrWhiteSpace(item))
            {
                continue;
            }

            var propertyFromQueryName = item.Split(" ")[0];

            var objectProperty = propertyTypeInfos.FirstOrDefault(pi => pi.Name.Equals(propertyFromQueryName, StringComparison.InvariantCultureIgnoreCase));

            if(objectProperty is null)
            {
                continue;
            }
            var direction = item.EndsWith(" desc") ? "descending" : "ascending";

            orderQueryBuilder.Append($"{objectProperty.Name.ToString()} {direction}, ");
        }

        var orderQuery = orderQueryBuilder.ToString().TrimEnd(',', ' ');

        return orderQuery;
    }
}
