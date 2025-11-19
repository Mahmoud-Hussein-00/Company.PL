using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Company.PL.DTOS
{
    public class SignInDTO
    {
        [Required(ErrorMessage ="Email is required !")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage ="Password is Required !")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }

    }
}
