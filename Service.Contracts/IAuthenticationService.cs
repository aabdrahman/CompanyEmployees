using Microsoft.AspNetCore.Identity;
using Shared.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts;

public interface IAuthenticationService
{
    Task<IdentityResult> RegisterUserRole(RoleForRegistrationDto roleForRegistration);
    Task<IdentityResult> RegisterUser(userForRegistrationDto userForRegistration);
    Task<bool> ValidateUser(UserForAuthenticationDto userForAuthentication);
    Task<TokenDto> GenerateToken(bool populateExp);
    Task<TokenDto> RefreshToken(TokenDto tokenDto);
}