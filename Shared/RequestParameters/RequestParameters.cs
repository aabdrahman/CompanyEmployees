using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.RequestParameters;

public abstract class RequestParameters
{
    const int maxPageSize = 50;
    public int pageNumber { get; set; } = 1;

    private int _pageSize = 2;

    public int pageSize
    {
        get
        {
            return _pageSize;
        }
        set
        {
            _pageSize = (pageSize > maxPageSize ? maxPageSize : pageSize);
        }
    }

    public string? orderBy { get; set; }
}
