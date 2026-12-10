
    using MVC_02.Models.Enums;
    using Microsoft.AspNetCore.Http;
    using MVC_02.Models.Enums;
    using System.ComponentModel.DataAnnotations;

    namespace MVC_02.ViewModels
    {
        public class MemberViewModel
        {
            public int Id { get; set; }

            [Required]
            [StringLength(50)]
            public string Name { get; set; } = null!;

            [Required]
            [EmailAddress]
            [StringLength(100)]
            public string Email { get; set; } = null!;

            [Required]
            [RegularExpression(@"^(010|011|012|015)[0-9]{8}$",
                ErrorMessage = "Enter a valid Egyptian phone number.")]
            public string Phone { get; set; } = null!;

            [Required]
            public DateTime DateOfBirth { get; set; }

            public Gender Gender { get; set; }

            [Required]
            public int BuildingNumber { get; set; }

            [Required]
            public string Street { get; set; } = null!;

            [Required]
            public string City { get; set; } = null!;

            public IFormFile? PhotoFile { get; set; }
        }
    }