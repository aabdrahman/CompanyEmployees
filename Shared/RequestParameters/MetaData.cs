using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.RequestParameters;

public class MetaData
{
    public int pageCount { get; set; }
    public int currentPage { get; set; }
    public int totalCount { get; set; }
    public int pageSize { get; set; }

    public bool hasPrevious => currentPage > 1;
    public bool hasNext => currentPage < totalCount;
}
