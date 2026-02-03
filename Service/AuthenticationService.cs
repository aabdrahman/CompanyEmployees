using AutoMapper;
using Contracts;
using Entities.ConfigurationModels;
using Entities.Exceptions;
using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Service.Contracts;
using Shared.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Service;

internal sealed class AuthenticationService : IAuthenticationService
{
    private readonly IMapper _mapper;
    private readonly ILoggerManager _loggerManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly UserManager<User> _userManager;
    private readonly IConfiguration _config;
    private readonly IOptions<JwtConfiguration> _configuration;
    private readonly JwtConfiguration _jwtConfiguration;
    private User? loginUser;

    public AuthenticationService(IMapper mapper, ILoggerManager loggerManager, 
                                RoleManager<Role> roleManager, UserManager<User> userManager,
                                IOptions<JwtConfiguration> configuration, IConfiguration config)
    {
        _mapper = mapper;
        _loggerManager = loggerManager;
        _roleManager = roleManager;
        _userManager = userManager;
        _configuration = configuration;
        _jwtConfiguration = _configuration.Value;
        _config = config;
        
    }

    public async Task<TokenDto> GenerateToken(bool populateExp)
    {
        var credentials = GetSigningCredentials();
        var claims = await GetSecurityClaims();
        var securityToken = GetSecurityToken(credentials, claims);

        var refreshToken = GenerateRefreshToken();

        loginUser!.refreshToken = refreshToken;

        if(populateExp)
        {
            loginUser.refreshTokenExpiryTime = DateTime.Now.AddSeconds(300);
        }

        await _userManager.UpdateAsync(loginUser);

        var handler = new JwtSecurityTokenHandler();
        var accessToken = handler.WriteToken(securityToken);

        return new TokenDto(token: accessToken, refreshToken: refreshToken);
    }

    public async Task<IdentityResult> RegisterUser(userForRegistrationDto userForRegistration)
    {

        var rolesNotExist = await CheckRoleExists(userForRegistration);

        if (rolesNotExist.Count != 0)
        {
            return IdentityResult.Failed(new IdentityError { Code = "01", Description = $"Provided roles: {String.Join(", ", userForRegistration.Roles)} does not exist." });
        }

        var userToAdd = _mapper.Map<User>(userForRegistration);

        var result = await _userManager.CreateAsync(userToAdd, userForRegistration.Password!);

        if(result.Succeeded)
        {
            await _userManager.AddToRolesAsync(userToAdd, userForRegistration.Roles);
        }

        return result;
    }

    public async Task<IdentityResult> RegisterUserRole(RoleForRegistrationDto roleForRegistration)
    {
        var roleToInsert = _mapper.Map<Role>(roleForRegistration);

        var result = await _roleManager.CreateAsync(roleToInsert);

        if(!result.Succeeded)
        {
            throw new RoleCreatedFailureException(roleToInsert);
        }

        return result;
    }

    public async Task<bool> ValidateUser(UserForAuthenticationDto userForAuthentication)
    {
        loginUser = await _userManager.FindByNameAsync(userForAuthentication.UserName);

        var result = loginUser != null && await _userManager.CheckPasswordAsync(loginUser, userForAuthentication.Password);

        if(!result)
        {
            _loggerManager.LogWarning($"{nameof(ValidateUser)}: Authentication Failed. Wrong Username or Password.");
        }
        return result;
    }

    private async Task<ICollection<string>> CheckRoleExists(userForRegistrationDto userForRegistration)
    {
        ICollection<string> rolesNotExists = [];
        foreach (var role in userForRegistration.Roles)
        {
            if (! await _roleManager.RoleExistsAsync(role))
            {
                rolesNotExists.Add(role);
            }
        }

        return rolesNotExists;
    }



    private async Task<List<Claim>> GetSecurityClaims()
    {
        var claims = new List<Claim>()
        {
            new Claim(ClaimTypes.Name, loginUser.UserName!)
        };

        var roles = await _userManager.GetRolesAsync(loginUser);

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        return claims;

    }
    private SigningCredentials GetSigningCredentials()
    {
        var securityKey = Encoding.UTF8.GetBytes(_config["JwT-Secrets"]!);
        var key = new SymmetricSecurityKey(securityKey);

        return new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    }

    private JwtSecurityToken GetSecurityToken(SigningCredentials signingCredentials, List<Claim> claims)
    {
        //var jwtSettings = _configuration.GetSection("JwTSettings");

        var jwtSecurityToken = new JwtSecurityToken
        (
            issuer: _jwtConfiguration.ValidIssuer,
            audience: _jwtConfiguration.ValidAudience,
            expires: DateTime.Now.AddSeconds(Convert.ToDouble(_jwtConfiguration.ExpiresAfter)),
            claims: claims,
            signingCredentials: signingCredentials
        );

        return jwtSecurityToken;
    }

    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];

        using(var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomNumber);

            return Convert.ToBase64String(randomNumber);
        }
    }

    private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        //var jwtSettings = _configuration.GetSection("JwTSettings");

        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidAudience = _jwtConfiguration.ValidAudience,
            ValidIssuer = _jwtConfiguration.ValidIssuer,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwT-Secrets"]!))
        };
        SecurityToken securityToken;
        var tokenHandler = new JwtSecurityTokenHandler();

        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out securityToken);

        var jwtSecurityToken = securityToken as JwtSecurityToken;

        if(jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        {
            throw new SecurityTokenException("Invalid Token");
        }

        return principal;
    }

    public async Task<TokenDto> RefreshToken(TokenDto tokenDto)
    {
        var principal = GetPrincipalFromExpiredToken(tokenDto.token);

        var user = await _userManager.FindByNameAsync(principal.Identity.Name);

        if (user == null || user.refreshToken != tokenDto.refreshToken || user.refreshTokenExpiryTime <= DateTime.Now)
        {
            throw new BadTokenException();
        }

        loginUser = user;

        return await GenerateToken(populateExp: false);
    }
}
