using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Claims;

namespace TestTask2.Models
{
    public class Account
    {
        [Key]
        public int NumAccount { get; set; }

        [StringLength(150)]
        public string NameClass { get; set; } = null!;

        // Навигационное свойство для связи с Class
        [ForeignKey("NameClass")]
        public virtual Classes Classes { get; set; } = null!;
    }
}
