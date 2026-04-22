using System.ComponentModel.DataAnnotations;

namespace Village_Information_System.Models
{
    public class digital_note
    {
        [Key]
        public int id { get; set; }
        public string? date { get; set; }
        public string? note_heading { get; set; }
        public string? note_details { get; set; }
    }
}
