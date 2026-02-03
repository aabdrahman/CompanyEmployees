using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.RequestParameters;

public class EmployeeRequestParameters : RequestParameters
{
    public uint minAge { get; set; }
    public uint maxAge { get; set; } = uint.MaxValue;

    public bool isValidAgeRange => minAge <= maxAge;

    public string? searchName { get; set; }

}
