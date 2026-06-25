using SurveyBasket.BLL.Abstractions;
using SurveyBasket.BLL.Dtos.Users;

namespace SurveyBasket.BLL.Interfaces;

public interface IUserRepository
{
    Task<Result<UserProfileResponse>> GetProfileAsync(string userId);
    Task<Result> UpdateProfileAsync(string userId, UpdateProfileRequest request);
    Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request);
}