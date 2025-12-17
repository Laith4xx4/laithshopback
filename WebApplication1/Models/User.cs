using Microsoft.AspNetCore.Identity;
using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{

    public class UserProfile
    {
        public int UserProfileId { get; set; }
        public string IdentityUserId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual IdentityUser IdentityUser { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Cart> Carts { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
    }
}
