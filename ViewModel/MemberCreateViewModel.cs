using GymMangement.Models.Enums;

namespace GymMangement.ViewModel
{

    using System.ComponentModel.DataAnnotations;
    using GymMangement.Models.Enums;

    public class MemberCreateViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Name must be between 3 and 100 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^01[0125][0-9]{8}$",
            ErrorMessage = "Enter a valid Egyptian phone number (e.g. 01012345678).")]
        [StringLength(11, MinimumLength = 11,
            ErrorMessage = "Phone number must be exactly 11 digits.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(150)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(MemberCreateViewModel), nameof(ValidateDateOfBirth))]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Select a valid gender.")]
        public Gender Gender { get; set; }

        [Range(1, 99999, ErrorMessage = "Building number must be greater than 0.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required.")]
        [StringLength(150, MinimumLength = 2,
            ErrorMessage = "Street must be between 2 and 150 characters.")]
        public string Street { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "City must be between 2 and 100 characters.")]
        public string City { get; set; }

        public static ValidationResult ValidateDateOfBirth(
            DateOnly dateOfBirth,
            ValidationContext context)
        {
            if (dateOfBirth >= DateOnly.FromDateTime(DateTime.Today))
            {
                return new ValidationResult("Date of birth must be in the past.");
            }

            return ValidationResult.Success;
        }
    }

}
