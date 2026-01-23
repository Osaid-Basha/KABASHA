using KASHOP.DAL;
using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace KASHOP.BLL.Service
{
    public class AuthenticatinService: IAuthenticatinService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailSender _emailSender;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthenticatinService( UserManager<ApplicationUser> userManager,IConfiguration configuration,IEmailSender emailSender,SignInManager<ApplicationUser> signInManager )
        {
            _userManager = userManager;
            _configuration = configuration;
            _emailSender = emailSender;
            _signInManager = signInManager;
        }

        public async Task<LoginResponse> LoginAsync(DAL.DTOs.Request.LoginRequest loginRequest)
        {
            try { 
            
                var user = await _userManager.FindByEmailAsync( loginRequest.Email );
                if (user is null) { 
                return new LoginResponse
                    {
                        Success = false,
                        Massege = "Invalid email or password.",
                        Errors = new List<string> { "User not found." }
                    };
                }
                if(await _userManager.IsLockedOutAsync(user))
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Massege = "Account locked.",
                        Errors = new List<string> { "Your account is locked. Please try again later." }
                    };
                }
               
                var isSignInResult= await _signInManager.CheckPasswordSignInAsync(user, loginRequest.Password, true);

                if(!isSignInResult.Succeeded)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Massege = "Invalid email or password.",
                        Errors = new List<string> { "Incorrect password." }
                    };
                }
                if (await _userManager.IsLockedOutAsync(user))
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Massege = "Account locked.",
                        Errors = new List<string> { "Your account is locked. Please try again later." }
                    };
                }
              
                if (isSignInResult.IsNotAllowed)
                {

                    return new LoginResponse
                    {
                        Success = false,
                        Massege = "Email not confirmed.",
                        Errors = new List<string> { "Please confirm your email before logging in." }
                    };
                }
            
                return new LoginResponse
                {
                    Success = true,
                    Massege = "Login successful.",
                    AccessToken = await GenerateAccessToken(user)
                };


            }
            catch (Exception ex)
            {
                return new LoginResponse
                {
                    Success = false,
                    Massege = "An error occurred during registration.",
                    Errors = new List<string> { ex.Message }
                };
            }

        }

        public async Task<RegisterResponse> RegisterAsync(DAL.DTOs.Request.RegisterRequest registerRequest)
        {
            try {  var user = registerRequest.Adapt<ApplicationUser>();
            var result= await _userManager.CreateAsync(user, registerRequest.Password);
            if (!result.Succeeded)
            {
                return new RegisterResponse
                {
                    Success = false,
                    Massege = "User registration failed.",
                    Errors = result.Errors.Select(e => e.Description).ToList()
                };
            }
            await _userManager.AddToRoleAsync(user, "User");
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                token = Uri.EscapeDataString(token);
                // Use query parameter name 'token' to match the ConfirmEmail endpoint parameters
                var emailUrl = $"http://localhost:5000/api/auth/Account/ConfirmEmail?token={token}&userId={user.Id}";
            await _emailSender.SendEmailAsync(user.Email, "Login Notification", $"You have successfully logged in {user.UserName}.<a href='{emailUrl}'>confirm email</a>");
                return new RegisterResponse { 
                Success = true, 
                Massege = "User registered successfully.",

            }; }
            catch (Exception ex)
            {
                return new RegisterResponse
                {
                    Success = false,
                    Massege = "An error occurred during registration.",
                    Errors = new List<string> { ex.Message }
                };
            }


        }
        public async Task<bool> ConfirmEmailAsync(string token,string usierId)
        {
            var user = await _userManager.FindByIdAsync(usierId);
            if (user == null)
            {
                return false;
            }
            var result = await _userManager.ConfirmEmailAsync(user, token);
           if(! result.Succeeded) { return false; }
           return true;


        }

        private async Task<string> GenerateAccessToken(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var userClaime=new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Role,string.Join(',', roles))


            };
           
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["jwt:IssuerSigningKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["jwt:ValidIssuer"],
                audience: _configuration["jwt:ValidAudience"],
                claims: userClaime,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<ForgotPasswordResponse> ForgotPasswordAsync(DAL.DTOs.Request.ForgotPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null) { 
            return new ForgotPasswordResponse
                {
                    Success = false,
                    Massege = "User not found.",
                    Errors = new List<string> { "No user associated with this email." }
                };
            }
            var random= new Random();
            var code= random.Next(100000, 999999).ToString();
            user.CodeResetPassword = code;
            user.CodeResetPasswordExpires = DateTime.UtcNow.AddMinutes(30);

            await _userManager.UpdateAsync(user);

            await _emailSender.SendEmailAsync(user.Email, "Password Reset Code", $"Your password reset code is: {code}");

            return new ForgotPasswordResponse
            {
                Success = true,
                Massege = "Password reset code sent to email."
            };


        }

        public async Task<ResetPasswordResponse> ResetPasswordAsync(ResetpasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return new ResetPasswordResponse
                {
                    Success = false,
                    Massege = "User not found.",
                    Errors = new List<string> { "No user associated with this email." }
                };
            }
            if (user.CodeResetPassword != request.Code || user.CodeResetPasswordExpires < DateTime.UtcNow)
            {
                return new ResetPasswordResponse
                {
                    Success = false,
                    Massege = "Invalid or expired reset code.",
                    Errors = new List<string> { "The reset code is invalid or has expired." }
                };
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var ressult= await _userManager.ResetPasswordAsync(user, token, request.Password);
            if (!ressult.Succeeded)
            {
                return new ResetPasswordResponse
                {
                    Success = false,
                    Massege = "Password reset failed.",
                    Errors = ressult.Errors.Select(e => e.Description).ToList()
                };
            }

            await _emailSender.SendEmailAsync(user.Email, "Password Reset Successful", "Your password has been successfully reset.");
            return new ResetPasswordResponse
            {
                Success = true,
                Massege = "Password has been reset successfully."
            };

        }

      
    }
 }

