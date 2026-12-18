namespace UniversityManagementSystem.Application.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateToken(
            string userId,
            string email,
            IList<string> roles,
            Guid? departmentId,
            Guid? studentId,
            Guid? lecturerId,
            bool mustChangePassword);
    }
}