
    using MVC_02.Models.Enums;
    using MVC_02.Models.Enums;
    using System.ComponentModel.DataAnnotations;

    namespace MVC_02.ViewModels
    {
        public class TrainerViewModel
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
            [RegularExpression(@"^(010|011|012|015)[0-9]{8}$")]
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

            [Required]
            [StringLength(100)]
            public string Speciality { get; set; } = null!;
        }
    }
