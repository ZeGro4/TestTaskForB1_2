using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestTask2.Models
{
    public class ClosingBalance
    {
        [Key]
        [Column("NumAccount")]
        public int NumAccount { get; set; }

        public double Active { get; set; }

        public double Passive { get; set; }

        [ForeignKey("NumAccount")]
        public virtual Account Account { get; set; }
    }
}
