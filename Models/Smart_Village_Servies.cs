using System.ComponentModel.DataAnnotations;

namespace Village_Information_System.Models
{
    public class Smart_Village_Servies
    {
        [Key]

        public int id { get; set; }

        public string all_Servies { get; set; }

        public string Name_Public { get; set; }
        public string Mobile_Public { get; set; }
        public string Public_Servies { get; set; }
        public string Public_msg { get; set; }


    }
}
