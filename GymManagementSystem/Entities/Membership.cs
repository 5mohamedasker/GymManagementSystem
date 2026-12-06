using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystem.Entities
{
    public class Membership : BaseEntity<int>
    {
        public int PlanId { get; set; }
        public Plan Plan { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; }


        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        public string Status => StartDate > DateOnly.FromDateTime(DateTime.Today)? "Upcoming"
                              : EndDate > DateOnly.FromDateTime(DateTime.Today)? "Active"
                              : "Expired";
    }
}