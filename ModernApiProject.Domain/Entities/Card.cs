using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class Card
    {
        [Key]
        public int CardID { get; set; }
        public string Status { get; set; }
        public decimal Fines { get; set; }

        // --- NAVIGATION PROPERTIES ADDED ---
        public virtual Customer? Customer { get; set; } 
        public virtual Employee? Employee { get; set; }

        public virtual ICollection<Rent> Rents { get; set; } = new List<Rent>();
    }
}