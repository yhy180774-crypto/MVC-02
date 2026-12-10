   using System.ComponentModel.DataAnnotations;

    namespace MVC_02.ViewModels
    {
        public class MembershipViewModel
        {
            [Range(1, int.MaxValue)]
            public int MemberId { get; set; }

            [Range(1, int.MaxValue)]
            public int PlanId { get; set; }
        }
    }
