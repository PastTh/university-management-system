using UniversityManagementSystem.Application.DTOs;

namespace UniversityManagementSystem.Application.Interfaces
{
    public interface ITranscriptService
    {
        Task<TranscriptDto> GetTranscriptAsync(Guid studentId);
    }
}