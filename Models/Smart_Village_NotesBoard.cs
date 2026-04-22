using System.ComponentModel.DataAnnotations;

namespace Village_Information_System.Models
{
    public class Smart_Village_NotesBoard
    {
        [Key]
        public int id {  get; set; }

        public string Date { get; set; }
        public string TypeAlert { get; set; }
        public string Notes { get; set; }

    }
}
