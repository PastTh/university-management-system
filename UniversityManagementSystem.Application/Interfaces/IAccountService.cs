using UniversityManagementSystem.Application.DTOs;

namespace UniversityManagementSystem.Application.Interfaces
{
    public interface IAccountService
    {
        Task<AccountCreatedDto> CreateLoginAsync(CreateLoginRequestDto request);
        Task<AccountCreatedDto> ResetPasswordAsync(ResetPasswordRequestDto request);
    }
}