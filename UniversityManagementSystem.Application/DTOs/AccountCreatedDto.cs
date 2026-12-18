namespace UniversityManagementSystem.Application.DTOs
{
    public class AccountCreatedDto
    {
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string TemporaryPassword { get; set; } = string.Empty;
    }
}