using KASHOP.DAL;
using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;
namespace KASHOP.BLL.Service
{
    public interface IAuthenticatinService
    {
        Task<RegisterResponse> RegisterAsync(RegisterRequest registerRequest);
        Task<LoginResponse> LoginAsync(LoginRequest loginRequest);
        Task<bool> ConfirmEmailAsync(string token, string usierId);
        Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request);
        Task<ResetPasswordResponse> ResetPasswordAsync(ResetpasswordRequest request);
        Task<LoginResponse> RefreshTokenAsync(TokenApiModel tokenApiModel);
    }
}
