using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SulyEcom.Application.Models.User
{
    public class UserLoginWithRefreshTokenRequest
    {
        public string RefreshToken { get; set; } = default!;
    }
}
