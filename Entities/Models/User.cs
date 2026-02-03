using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models;

public class User : IdentityUser
{
    public string firstName {  get; set; }
    public string lastName { get; set; }
    public string? refreshToken { get; set; }
    public DateTime refreshTokenExpiryTime { get; set; }
}
