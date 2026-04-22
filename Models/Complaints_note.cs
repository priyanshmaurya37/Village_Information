using System.ComponentModel.DataAnnotations;

namespace Village_Information_System.Models
{
    public class Complaints_note
    {
        [Key]
        public int id { get; set; }

        public string name { get; set; }
        public string mobile { get; set; }
        public string vill_name { get; set; }
        public string complaint_category { get; set; }
        public string complaint_details { get; set; }
    }
}
