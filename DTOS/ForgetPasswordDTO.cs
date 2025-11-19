using System.ComponentModel.DataAnnotations;

namespace Company.PL.DTOS
{
    public class ForgetPasswordDTO
    {
        [Required(ErrorMessage = "Email is required !")]
        [EmailAddress]
        public string Email { get; set; }
    }
}
