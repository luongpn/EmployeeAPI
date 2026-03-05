using System.ComponentModel.DataAnnotations;

namespace EmployeeAPI.Models
{
    public class User : BaseModel
    {
        [StringLength(255)]
        public int Username { get; set; }
        [StringLength(20)]
        public string Phone { get; set; }
        [StringLength(300)]
        public string Password { get; set; }
        [StringLength(255)]
        public string? Avatar { get; set; }
    }
}
