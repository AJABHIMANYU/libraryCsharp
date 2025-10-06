using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class Location
    {
        [Key]
        public string Address { get; set; }

        // --- MISSING PROPERTY ADDED ---
        public virtual ICollection<Branch> Branches { get; set; } = new List<Branch>();
        
        // You can remove the Rents collection, as a Location is not directly related to a Rent.
        // public virtual ICollection<Rent> Rents { get; set; } = new List<Rent>(); 
        
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
        public virtual ICollection<Video> Videos { get; set; } = new List<Video>();
    }
}