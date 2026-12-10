
    using System.ComponentModel.DataAnnotations;

    namespace MVC_02.ViewModels
    {
        public class SessionViewModel
        {
            public int Id { get; set; }

            [Required]
            [StringLength(500)]
            public string Description { get; set; } = null!;

            [Range(1, 25)]
            public int Capacity { get; set; }

            public DateTime StartDate { get; set; }

            public DateTime EndDate { get; set; }

            [Range(1, int.MaxValue)]
            public int TrainerId { get; set; }



        public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
    Trainers
        { get; set; } = new();
    }
    }