using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestTask2.Models
{
    public class TurnOver
    {
        [Key]
        [Column("NumAccount")]
        public int NumAccount { get; set; }

        public double Debit { get; set; }

        public double Credit { get; set; }

        [ForeignKey("NumAccount")]
        public virtual Account Account { get; set; }
    }
}
