using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToOneAPIDemo.Models
{
    public class Person
    {
        [Key]
        public int PersonId { get; set; }

        public string Name { get; set; }

        // Navigation Property (One-to-One)
        public Passport Passport { get; set; }
    }
}
