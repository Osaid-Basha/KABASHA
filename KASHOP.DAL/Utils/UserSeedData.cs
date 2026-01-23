using KASHOP.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.Utils
{
    public class UserSeedData : ISeedData
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserSeedData(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task DataSeed()
        {
            if (!await _userManager.Users.AnyAsync())
            {
                var user1 = new ApplicationUser
                {
                    UserName = "OsaydAdmin",
                    Email = "albashaosayd@gmail.com",
                    FullName = "Osayd Albasha",
                    EmailConfirmed = true,

                };
                var user2 = new ApplicationUser
                {
                 
                    UserName = "AameerAdmin",
                    Email = "albashaameer@gmail.com",
                    FullName = "Ameer Albasha",
                    EmailConfirmed = true,

                };
                var user3 = new ApplicationUser
                {
                    UserName = "AseelUser",
                    Email = "albashaaseel@gmail.com",
                    FullName = "Aseel Albasha",
                    EmailConfirmed = true,

                };
                await _userManager.CreateAsync(user1, "Osayd_2004");
                await _userManager.CreateAsync(user2, "Osayd_2004");
                await _userManager.CreateAsync(user3, "Osayd_2004");
                await _userManager.AddToRoleAsync(user1, "SuperAdmin");
                await _userManager.AddToRoleAsync(user2, "Admin");
                await _userManager.AddToRoleAsync(user3, "User");
            }
        }
    }
}
