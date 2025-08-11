using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace codefirst.Models
{ 
    public class booking
    {
        [Key]
        public int bookid { get; set; }
        public string bookname { get; set; }
        public decimal bookprice { get; set; }

        public int categoryId { get; set; }

        [ForeignKey("categoryId")]
        public category category { get; set; }

    }
}
