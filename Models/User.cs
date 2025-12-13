using kpi_icr_project.Enums;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace kpi_icr_project.Models
{
    public class User
    {
        [Column("Id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("Username")]
        [StringLength(100)]
        [Required]
        public string Username { get; set; }

        [Column("Password")]
        [StringLength(100)]
        [Required]
        public string Password { get; set; }

        [Column("Role")]
        [Required]
        public UserRole Role { get; set; } = UserRole.User;

        public string? RefreshToken { get; set; }

        public DateTime? RefreshTokenExpiryTime { get; set; }
    }
}
