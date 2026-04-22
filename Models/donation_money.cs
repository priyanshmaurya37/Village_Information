using System.ComponentModel.DataAnnotations;

namespace Village_Information_System.Models
{
    public class donation_money
    {
        [Key]

        public int id { get; set; }

        public string? name { get; set; }    
        public string? fathername { get; set; }    
        public string? age { get; set; }    
        public string? gender { get; set; }    
        public string? mobile { get; set; }    
        public string? donate_money { get; set; }         
        public string? payment_mode {  get; set; }
        public string? payment_id { get; set; }
        public string? date { get;set; }
    }
}
