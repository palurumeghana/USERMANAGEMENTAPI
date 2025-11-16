using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementAPI.Models
{
    public class User
    {
        [Range(1, int.MaxValue, ErrorMessage = "Id must be greater than 0")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MinLength(3, ErrorMessage = "First Name must be at least 3 characters long")]
        public string FirstName { get; set; } = string.Empty;
        
        [MinLength(3, ErrorMessage = "Last Name must be at least 3 characters long")]
        public string Lastname { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = string.Empty;

        [MinLength(2, ErrorMessage = "Department must be at least 2 characters long")]
        public string Department { get; set; } = string.Empty;
    }
}