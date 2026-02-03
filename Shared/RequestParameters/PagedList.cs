using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.RequestParameters;

public class PagedList<T> : List<T>
{
    public MetaData MetaData { get; set; }

    public PagedList(List<T> items, int count, int pageNumber, int pageSize)
    {
        MetaData = new MetaData()
        {
            totalCount = count,
            pageSize = pageSize,
            currentPage = pageNumber,
            pageCount = (int) Math.Ceiling(count /(double) pageSize),
        };

        AddRange(items);
    }

    public static PagedList<T> ToPagedList(IEnumerable<T> source, int count, int pageNumber, int pageSize)
    {
        var recordCount = count;

        var items = source./*Skip((pageNumber - 1) * pageSize).Take(pageSize).*/ToList();

        return new PagedList<T>(items, recordCount, pageNumber, pageSize);
    }
}
