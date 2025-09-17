using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestTask2.Models
{
    public class Classes
    {
        [Key]
        [StringLength(150)]
        public string NameClass { get; set; } = null!;

        public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}
