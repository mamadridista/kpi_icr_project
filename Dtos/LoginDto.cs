using System.ComponentModel.DataAnnotations;

namespace kpi_icr_project.Dtos
{
    public class LoginDto
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }

}
