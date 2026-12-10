
    namespace MVC_02.Models
    {
        public class Membership
        {
            public int Id { get; set; }

            public int MemberId { get; set; }

            public Member Member { get; set; } = null!;

            public int PlanId { get; set; }

            public Plan Plan { get; set; } = null!;

            public DateTime StartDate { get; set; }

            public DateTime EndDate { get; set; }

            public bool IsCancelled { get; set; }

            // Computed in C# and not stored in the database
            public string Status
            {
                get
                {
                    if (IsCancelled)
                        return "Cancelled";

                    return EndDate > DateTime.Now ? "Active" : "Expired";
                }
            }
        }
    }