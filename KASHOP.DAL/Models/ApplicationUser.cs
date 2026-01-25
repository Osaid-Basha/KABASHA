using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string FullName { get; set; }
        public string? City { get; set; }

        public string? street { get; set; }
        public string? CodeResetPassword { get; set; }
        public DateTime? CodeResetPasswordExpires { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpires { get; set; }


    }
}
