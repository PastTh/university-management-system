using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.Application.DTOs
{
    public class CreateDepartmentDto
    {
        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;
    }
}