using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    public class UserProfileCreateViewModel
    {
        [Required]
        public string Email { get; set; } = string.Empty; // ✅ أضفنا البريد

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public List<OrderCreateViewModel> Orders { get; set; } = new List<OrderCreateViewModel>();
    }
}
