using Newtonsoft.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Company.PL.DTOS
{
    public class CreateEmployeeDTO
    {
        [Required (ErrorMessage = "Name is Required!")]
        public string Name { get; set; }

        [Range(18,60,ErrorMessage = "Age must be between 18 and 60")]
        public int? Age { get; set; }

        [Required(ErrorMessage = "Email is Required!")]
        [EmailAddress]
        public string Email { get; set; }

        [RegularExpression(@"^\d{1,3}\s+[A-Za-z]+\s+[A-Za-z]+\s+[A-Za-z]+$",
        ErrorMessage = "Address must be in the format: 'StreetNumber StreetName City Country' (e.g. '15 Tahrir Cairo Egypt')")]
        public string Address { get; set; }

        [Phone]
        [Required (ErrorMessage ="Phone is Required!")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Salary is Required!")]
        public decimal Salary { get; set; }

        public bool IActive { get; set; }
        public bool IsDeleted { get; set; }

        [Required(ErrorMessage = "HiringDate is Required!")]
        public DateTime HiringDate { get; set; }

        [Required(ErrorMessage = "CreateAt is Required!")]
        public DateTime CreateAt { get; set; }
        public int? DepartmentId { get; set; }
        public string? ImageName { get; set; }
        public IFormFile? Image {  get; set; }
    }
}
