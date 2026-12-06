using GymManagementSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Trainers
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        [Display(Name = "Full name")]
        public string Name { get; set; }




        [Required(ErrorMessage = "Email is Required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 characters")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }




        [Required(ErrorMessage = "Phone is Required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phonr number must be a valid ")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; }




        [Required(ErrorMessage = "Date Of Birth is Required")]
        [DataType(DataType.Date)]
        [Display(Name = " Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }




        [Required(ErrorMessage = "Gender is Required")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Gender is Required")]
        public Gender Gender { get; set; }


        [Required(ErrorMessage = "Speciality is Required")]
        [EnumDataType(typeof(Speciality), ErrorMessage = "Choose a valid speciality")]
        public Speciality Speciality { get; set; }


        [Required(ErrorMessage = "Building Number is Required")]
        [Range(1, 9000, ErrorMessage = "Building number must by between 1 and 9000")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }




        [Required(ErrorMessage = "Street is Required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters and spaces")]
        public string Street { get; set; }




        [Required(ErrorMessage = "City is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
        public string City { get; set; }
    }
}
