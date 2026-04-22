using Microsoft.EntityFrameworkCore;

namespace Village_Information_System.Models
{
    public class DatabaseConnection : DbContext
    {
        public DatabaseConnection(DbContextOptions options) : base(options)
        {
        }

     

        // Admin Login Data
        public DbSet<Admin_Login> Admin_Login {  get; set; }

        // Contect all popple
        public DbSet<massage_contact> massage_contact { get; set; }

        // Digital Board notes
        public DbSet<digital_note> digital_Note { get; set; }

        // all people data in village
        public DbSet<all_people_data> all_people_data { get; set; }

        // donate_money data add 
        public DbSet<donation_money> donation_money { get; set; }

        // complaint_details
        public DbSet<Complaints_note> Complaints_note { get; set; }

        //Smart_Village_Servies
        public DbSet<Smart_Village_Servies> Smart_Village_Servies {  get; set; }
    }
}
