using System;
using System.ComponentModel.DataAnnotations;

namespace CRUD_OPP.Models
{
    public class UserReg
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string? FullName { get; set; }



        [Required(ErrorMessage = "Mail id is required")]
        [EmailAddress(ErrorMessage = "Enter valid email")]
        public string? MailId { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }


        [Required(ErrorMessage = "Phone number is required")]
        [Phone]
        public string? MobileNo { get; set; }



        [Required(ErrorMessage = "DOB is required")]
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }



        [Required(ErrorMessage = "Select Gender")]
        public bool Gender { get; set; }


        public string? ResetToken { get; set; }
        public DateTime? TokenExpiry { get; set; }


    }
}
