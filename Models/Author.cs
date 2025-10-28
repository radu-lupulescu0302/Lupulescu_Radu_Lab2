using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Lupulescu_Radu_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;  

        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            { 
                return FirstName + " " + LastName;
            }
        }
        public ICollection<Book>? Books { get; set; }          
    }
}