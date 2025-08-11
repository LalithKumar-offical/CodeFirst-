using Microsoft.EntityFrameworkCore;

namespace codefirst.Models
{

    // inherit from dbcontext performs all db manipulations our DB
    public class bookingcontext:DbContext
    {
        // list of bookings for booking entity referred as DbSet
        public DbSet<booking> bookings { get;set; }
        public DbSet<category> categories { get;set; }
        public bookingcontext(DbContextOptions<bookingcontext> options) : base(options) // constructor called during execution
        {

        }

    }
}
