using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToOneAPI_Demo.Models
{
    public class Passport
    {
        [Key, ForeignKey("Person")] // Makes this a one-to-one relationship
        public int PersonId { get; set; }

        public string PassportNumber { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly ExpiryDate { get; set; }

        // Navigation property
        public Person Person { get; set; }
    }
}
