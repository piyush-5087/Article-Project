using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Domain.Users.Events;

public record UserCreated(User User, string ResetPasswordToken);


