using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace KASHOP.BLL.Service
{
    public interface ITokenService
    {
        Task<string> GenarateAccessToken(ApplicationUser user);
        Task<string> GenarateRefreshToken();
       
        ClaimsPrincipal GetPrincipalFormExpiredToken(string token);
    }
}
