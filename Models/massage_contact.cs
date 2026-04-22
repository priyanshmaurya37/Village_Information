using System.ComponentModel.DataAnnotations;

namespace Village_Information_System.Models
{
    public class massage_contact
    {
        [Key]

        public int id { get; set; }

        public string? name { get; set; }
        public string? mobile { get; set; }
        public string? email { get; set; }
        public string? massage { get; set; }
    }
}
