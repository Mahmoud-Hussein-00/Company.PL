using System.ComponentModel.DataAnnotations;

namespace Company.PL.DTOS
{
    public class CreateDepartmentDTO
    {
        [Required (ErrorMessage ="Name is Required!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Code is Required!")]
        public string Code { get; set; }

        [Required(ErrorMessage = "CreateAt is Required!")]
        public DateTime CreateAt { get; set; }
    }
}
