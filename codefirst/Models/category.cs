using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace codefirst.Models
{
    public class category
    {
        [Key]
        public int categoryId { get; set; }
        public string? categoryName { get; set; }

        public IList<booking> bookings { get; set; }
    }
}
