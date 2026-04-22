using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace Village_Information_System.Models
{
    public class all_people_data
    {
        [Key]
        public int id { get; set; }
        public string? name { get; set; }
        public string? gender { get; set; }
        public string? age { get; set; }
        public string? fathername { get; set; }
        public string? contact { get; set; }
    }
}
