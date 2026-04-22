using System.ComponentModel.DataAnnotations;

namespace Village_Information_System.Models
{
    public class Admin_Login
    {
        [Key]
        public int id { get; set; }
        [Required(ErrorMessage ="Fill the Admin Email")]
        public string? email { get; set; }

        [Required(ErrorMessage = "Fill the Password Email")]
        public string? password { get; set; }
    }
}
