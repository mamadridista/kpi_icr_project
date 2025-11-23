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
        [StringLength(50)]
        public string? Role { get; set; } = "User";
    }
}
