using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Domain.Users
{
    public partial class UserRole:IdentityUserRole<int>
    {
        public DateTime? StartDate {  get; set; }
        public DateTime? ExpiringDate {  get; set; }
    }
}
