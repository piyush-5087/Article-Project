
using Articles.Security;
using Auth.Application;
using Blocks.AspNetCore.Extensions;
using Blocks.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Auth.API.Features.Login;

[AllowAnonymous]
[HttpPost("login")]
public class LoginEndpoint(
    UserManager<User> _userManager,
    SignInManager<User> _signInManager,
    TokenFactory tokenFactory) : Endpoint<LoginCommand, LoginResponse>
{
    public override async Task HandleAsync(LoginCommand command, CancellationToken ct)
    {
        var user = await _userManager.FindByEmailAsync(command.Email);
        if (user is null)
            throw new BadRequestException($"User not found {command.Email}");
        //ThrowError("User not found", (int)HttpStatusCode.BadRequest);

        var result = await _signInManager.CheckPasswordSignInAsync(user, command.Password, lockoutOnFailure: false);
        if (!result.Succeeded)
            throw new BadRequestException($"Invalid Credentials for {command.Email}");

        var userRoles = await _userManager.GetRolesAsync(user);

        // generate token
        var jwtToken = tokenFactory.GenerateJWTToken(user.Id.ToString(), user.FirstName, command.Email, userRoles, Array.Empty<Claim>());
        var refreshToken = tokenFactory.GenerateRefreshToken(HttpContext.GetClientIpAddress());
        user.AddRefreshToken(refreshToken);
        await _userManager.UpdateAsync(user);

        await Send.OkAsync(new LoginResponse(command.Email, jwtToken, refreshToken.Token));
    }

}
