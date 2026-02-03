using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.ConfigurationModels;

public class JwtConfiguration
{
    public string Section {  get; set; } = "JwTSettings";

    public string? ValidIssuer { get; set; }
    public string? ValidAudience { get; set; }
    public string? ExpiresAfter { get; set; }
}
