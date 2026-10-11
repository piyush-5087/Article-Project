using Auth.Domain.Role;
using Auth.Domain.User.ValueObjects;
using Blocks.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Domain.Users;

public partial class User
{
    public static User Create(IUserCreationInfo userInfo)
    {
        if (userInfo.UserRoles.IsNullOrEmpty())
            throw new ArgumentException("User must have at least one role.", nameof(userInfo.UserRoles));

        var user = new User
        {
            UserName = userInfo.Email,
            Email = userInfo.Email,
            FirstName = userInfo.FirstName,
            LastName = userInfo.LastName,
            Gender = userInfo.Gender,
            PhoneNumber = userInfo.PhoneNumber,
            PictureUrl = userInfo.PictureUrl,
            Honorific = HonorificTitle.FromEnum(userInfo.Honorific),
            ProfessionalProfile = ProfessionalProfile.Create(userInfo.Position, userInfo.CompanyName, userInfo.Affiliation),
            _userRoles = userInfo.UserRoles.Select(r => UserRole.Create(r)).ToList()
        };

        //todo   create domain event

        return user;
    }

    public void AddRefreshToken(RefreshToken refreshToken)
    {
        _refreshTokens.Add(refreshToken);
    }
}
