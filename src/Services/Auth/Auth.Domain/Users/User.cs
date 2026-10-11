using Auth.Domain.Role;
using Auth.Domain.User.Enums;
using Auth.Domain.User.ValueObjects;
using Blocks.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Domain.Users;

public partial class User:IdentityUser<int>, IEntity
{
    public required string FirstName {  get; set; }
    public required string LastName {  get; set; }

    public string FullName => FirstName + " " + LastName;

    public Gender Gender {  get; set; }
    public HonorificTitle? Honorific {  get; set; }

    public ProfessionalProfile? ProfessionalProfile { get; set; }
    public string? PictureUrl { get; set; } = null!;
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    public DateTime? LastLogin {  get; set; }
    private List<UserRole> _userRoles = new List<UserRole>();
    public virtual IReadOnlyList<UserRole> UserRoles => _userRoles;

    private List<RefreshToken> _refreshTokens = new();
    public virtual IReadOnlyList<RefreshToken> RefreshTokens => _refreshTokens;
    
    
}
