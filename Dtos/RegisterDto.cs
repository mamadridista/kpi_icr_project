using System.ComponentModel.DataAnnotations;

namespace kpi_icr_project.Dtos
{
    public class RegisterDto
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        public kpi_icr_project.Enums.UserRole Role { get; set; } = kpi_icr_project.Enums.UserRole.User;
    }

}
