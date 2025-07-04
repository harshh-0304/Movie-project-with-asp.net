


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Movie
    {

        public int id { get; set; }
        public string? title { get; set; }

        [Display(Name = "Release Date")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }
        
        public string? genre { get; set; }
        [Column(TypeName = "decimal(18,2)"]
        public decimal price { get; set; }
    }
}
