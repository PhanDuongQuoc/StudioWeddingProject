using StudioWeddingServer.DTOs.UserPageDTOs.ProfileDTOs;

namespace StudioWeddingServer.Services.UserPageServices.ProfileServices;

public interface IProfileService
{
    Task<ProfileResponse> GetProfileAsync(Guid userId);
    Task<ProfileResponse> UpdateProfileAsync(Guid userId, UpdateProfileRequest request);
    Task<SimpleActionResponse> ChangePasswordAsync(Guid userId, ChangePasswordRequest request);
}
