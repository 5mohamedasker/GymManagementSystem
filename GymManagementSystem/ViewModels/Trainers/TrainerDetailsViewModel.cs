using GymManagementSystem.Entities;

namespace GymManagementSystem.ViewModels.Trainers
{
    public class TrainerDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Gender { get; set; }
        public string Specialty { get; set; }
        public string Address { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public DateOnly HiredDate { get; set; }
        public ICollection<Session> Sessions { get; set; }
    }
}
