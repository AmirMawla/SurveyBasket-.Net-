using Microsoft.AspNetCore.Identity.Data;
using SurveyBasket.BLL.Abstractions;
using SurveyBasket.BLL.Dtos.AuthenticationDtos;
using SurveyBasket.DAL.Models;
using SurveyBasket.PL.Dtos.AuthenticationDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Interfaces;
public interface IAuthRepository 
{
    Task<Result<AuthResponse>> LogIn(string Email, string password , CancellationToken cancellationToken = default);
    Task<Result<AuthResponse>> GetRefreshToken(string Token ,string RefreshToken, CancellationToken cancellationToken = default);
    Task<Result> RevokeRefreshToken(string Token, string RefreshToken, CancellationToken cancellationToken = default);

    Task<Result> RegisterAsync(Dtos.AuthenticationDtos.RegisterRequest request, CancellationToken cancellationToken = default);
    Task<Result> ConfirmEmailAsync(Dtos.AuthenticationDtos.ConfirmEmailRequest request);

    Task<Result> ResendConfirmationEmailAsync(Dtos.AuthenticationDtos.ResendConfirmationEmailRequest request);

    Task<Result> SendResetPasswordCodeAsync(string email);
    Task<Result> ResetPasswordAsync(Dtos.AuthenticationDtos.ResetPasswordRequest request);
}

