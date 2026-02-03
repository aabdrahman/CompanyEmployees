using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.RequestParameters;

public class CompanyRequestParameters : RequestParameters
{
    public string? filterCountry {  get; set; } = string.Empty;
    public string? filterName {  get; set; }
}
