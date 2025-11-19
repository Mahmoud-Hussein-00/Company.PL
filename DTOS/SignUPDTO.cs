using System.ComponentModel.DataAnnotations;

namespace Company.PL.DTOS
{
    public class SignUPDTO
    {
        [Required(ErrorMessage ="UserName is Required !")]
        public string UserName {  get; set; }

        [Required(ErrorMessage = "FirstName is Required !")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "LastName is Required !")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is Required !")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is Required !")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "Password must be at least 8 characters long, contain uppercase, lowercase, number, and special character.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password is Required !")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }

        public bool IsAgree { get; set; }

    }
}
