using System.ComponentModel.DataAnnotations;

namespace OneToOneAPI_Demo.Models
{
    public class Person
    {
        [Key]
        public int PersonId { get; set; }

        public string Name { get; set; }

        // Navigation property (One-to-One)
        public Passport Passport { get; set; }
    }
}
