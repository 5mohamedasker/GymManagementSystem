namespace GymManagementSystem.ViewModels.Memberships
{
    public class MembershipViewModel
    {
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public string PlanName { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Status { get; set; } 
        public int RemainingDays => Math.Max(0,EndDate.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber);
    }
}
