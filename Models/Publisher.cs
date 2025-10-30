using Timar_Miruna_lab2.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Timar_Miruna_lab2.Models
{
    public class Publisher
    {
        public int ID { get; set; }
        [Display(Name = "Publisher Name")]
        [Required]
        public string PublisherName { get; set; }
        public ICollection<Book>? Books { get; set; }
    }
}
